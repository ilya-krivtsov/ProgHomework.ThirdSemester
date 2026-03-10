// <copyright file="MyThreadPool.cs" company="Ilya Krivtsov">
// Copyright (c) Ilya Krivtsov. All rights reserved.
// </copyright>

namespace MyThreadPool;

using System.Collections.Concurrent;

/// <summary>
/// A custom thread pool implementation that manages a collection of worker threads.
/// </summary>
public sealed class MyThreadPool : IDisposable
{
    private readonly BlockingCollection<WorkItem> queue = [];
    private readonly Thread[] threads;
    private readonly int threadCount;
    private volatile bool isShuttingDown;

    /// <summary>
    /// Initializes a new instance of the <see cref="MyThreadPool"/> class.
    /// </summary>
    /// <param name="threadCount">The number of threads to create in the thread pool.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="threadCount"/> is less than or equal to zero.</exception>
    public MyThreadPool(int threadCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(threadCount, nameof(threadCount));

        this.threadCount = threadCount;
        threads = new Thread[threadCount];

        for (int i = 0; i < threadCount; i++)
        {
            var thread = new Thread(WorkerLoop)
            {
                IsBackground = true,
                Name = $"WorkerThread#{i}",
            };
            threads[i] = thread;
            thread.Start();
        }
    }

    /// <summary>
    /// Gets a value indicating whether the thread pool is shutting down.
    /// </summary>
    public bool IsShuttingDown => isShuttingDown;

    /// <summary>
    /// Queues a function to the thread pool for execution.
    /// </summary>
    /// <typeparam name="TResult">The type of the result returned by the function.</typeparam>
    /// <param name="function">The function to execute.</param>
    /// <returns>A task representing the submitted function.</returns>
    /// <exception cref="InvalidOperationException">Thrown when the thread pool is shutting down.</exception>
    public IMyTask<TResult> Queue<TResult>(Func<TResult> function)
    {
        var task = new MyTask<TResult>(this, function);
        Queue(task);
        return task;
    }

    /// <summary>
    /// Shuts down the thread pool.
    /// </summary>
    public void Shutdown()
    {
        if (isShuttingDown)
        {
            return;
        }

        isShuttingDown = true;

        while (queue.TryTake(out var workItem))
        {
            SignalShutdownToWorkItem(workItem);
        }

        queue.CompleteAdding();

        foreach (var thread in threads)
        {
            thread.Join();
        }
    }

    /// <summary>
    /// Releases all resources used by the thread pool.
    /// </summary>
    public void Dispose()
    {
        Shutdown();
        queue.Dispose();
    }

    /// <summary>
    /// Queues a continuation function to the thread pool.
    /// </summary>
    /// <typeparam name="TResult">The type of the result returned by the continuation.</typeparam>
    /// <param name="task">The task to attach the continuation to.</param>
    internal void Queue<TResult>(MyTask<TResult> task)
    {
        if (isShuttingDown)
        {
            throw new InvalidOperationException("Cannot submit tasks to a shutdown thread pool");
        }

        var workItem = new WorkItem<TResult>(task);
        queue.Add(workItem);
    }

    private void WorkerLoop()
    {
        while (!isShuttingDown || !queue.IsCompleted)
        {
            if (queue.TryTake(out var workItem, 10))
            {
                workItem.Execute();
            }
        }
    }

    private void SignalShutdownToWorkItem(WorkItem workItem)
        => workItem.EndWithException(new InvalidOperationException("Thread pool shutdown"));

    private abstract class WorkItem
    {
        public abstract void Execute();

        public abstract void EndWithException(Exception exception);
    }

    private class WorkItem<TResult>(MyTask<TResult> task) : WorkItem
    {
        public override void Execute() => task.Run();

        public override void EndWithException(Exception exception) => task.EndWithException(exception);
    }
}
