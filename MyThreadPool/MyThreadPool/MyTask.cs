// <copyright file="MyTask.cs" company="Ilya Krivtsov">
// Copyright (c) Ilya Krivtsov. All rights reserved.
// </copyright>

namespace MyThreadPool;

using System.Diagnostics;

/// <summary>
/// Represents a task that can be submitted to a thread pool for asynchronous execution.
/// </summary>
/// <typeparam name="TResult">The type of the task result.</typeparam>
internal class MyTask<TResult>(MyThreadPool threadPool, Func<TResult> func) : IMyTask<TResult>
{
    private readonly MyThreadPool threadPool = threadPool;
    private readonly ManualResetEventSlim completedEvent = new(false);
    private readonly Lock continuationsLock = new();
    private readonly List<ContinuationRunner> continuations = [];
    private TResult? result;
    private Exception? exception;
    private volatile bool isCompleted;

    /// <inheritdoc/>
    public bool IsCompleted => isCompleted;

    /// <inheritdoc/>
    public TResult Result
    {
        get
        {
            completedEvent.Wait();

            if (exception != null)
            {
                throw new AggregateException(exception);
            }

            Debug.Assert(result != null, "should be non-null");

            return result;
        }
    }

    /// <inheritdoc/>
    public IMyTask<TNewResult> ContinueWith<TNewResult>(Func<TResult, TNewResult> func)
    {
        if (isCompleted && !threadPool.IsShuttingDown)
        {
            return threadPool.Queue(() => func(result!));
        }

        var newTask = new MyTask<TNewResult>(threadPool, () => func(Result));
        lock (continuationsLock)
        {
            continuations.Add(new ContinuationRunner<TNewResult>(this, newTask));
        }

        return newTask;
    }

    /// <summary>
    /// Sets the exception that caused the task to fail.
    /// </summary>
    /// <param name="exception">The exception.</param>
    internal void EndWithException(Exception exception)
    {
        this.exception = exception;
        Complete();
    }

    /// <summary>
    /// Runs task.
    /// </summary>
    internal void Run()
    {
        try
        {
            var result = func();
            this.result = result;
        }
        catch (Exception ex)
        {
            exception = ex;
        }

        Complete();
    }

    private void Complete()
    {
        isCompleted = true;
        completedEvent.Set();
        RunContinuations();
    }

    private void RunContinuations()
    {
        lock (continuationsLock)
        {
            foreach (var continuation in continuations)
            {
                continuation.Run();
            }

            continuations.Clear();
        }
    }

    private abstract class ContinuationRunner
    {
        public abstract void Run();
    }

    private class ContinuationRunner<TNewResult>
        (MyTask<TResult> sourceTask, MyTask<TNewResult> task) : ContinuationRunner
    {
        public override void Run()
        {
            if (sourceTask.exception != null)
            {
                task.EndWithException(sourceTask.exception);
                return;
            }

            if (task.threadPool.IsShuttingDown)
            {
                task.EndWithException(new InvalidOperationException("Thread pool has been shut down"));
                return;
            }

            task.threadPool.Queue(task);
        }
    }
}
