// <copyright file="ThreadPoolTests.cs" company="Ilya Krivtsov">
// Copyright (c) Ilya Krivtsov. All rights reserved.
// </copyright>

namespace MyThreadPool.Tests;

using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using NUnit.Framework;

public class ThreadPoolTests
{
    private MyThreadPool threadPool;

    private static int ThreadCount => 2;

    [SetUp]
    public void Setup()
    {
        threadPool = new(ThreadCount);
    }

    [TearDown]
    public void Teardown()
    {
        threadPool.Dispose();
    }

    [Test]
    public void Queue_SimpleTask_ReturnsCorrectResult()
    {
        var task = threadPool.Queue(() => 2 + 2);
        Assert.That(task.Result, Is.EqualTo(4));
    }

    [Test]
    public void Queue_MultipleTasks_AllComplete()
    {
        var task1 = threadPool.Queue(() => 1 + 1);
        var task2 = threadPool.Queue(() => 2 + 2);
        var task3 = threadPool.Queue(() => 3 + 3);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(task1.Result, Is.EqualTo(2));
            Assert.That(task2.Result, Is.EqualTo(4));
            Assert.That(task3.Result, Is.EqualTo(6));
        }
    }

    [Test]
    public void IsCompleted_ReturnsTrueAfterCompletion()
    {
        var task = threadPool.Queue(() =>
        {
            Thread.Sleep(50);
            return 42;
        });

        Assert.That(task.IsCompleted, Is.False);

        var result = task.Result;
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result, Is.EqualTo(42));
            Assert.That(task.IsCompleted, Is.True);
        }
    }

    [Test]
    public void Queue_Exception_ThrowsAggregateException()
    {
        var task = threadPool.Queue<int>(() => throw new InvalidOperationException("Test exception"));

        Assert.Throws<AggregateException>(() => _ = task.Result);
    }

    [Test]
    public void Queue_Exception_AggregateExceptionContainsInnerException()
    {
        var task = threadPool.Queue<int>(() => throw new InvalidOperationException("Test exception"));

        var ex = Assert.Throws<AggregateException>(() => _ = task.Result);
        Assert.That(ex.InnerExceptions.Any(e => e is InvalidOperationException), Is.True);
    }

    [Test]
    public void ContinueWith_ChainedTask_ExecutesAfterFirst()
    {
        var task = threadPool.Queue(() => 2 * 2);
        var continuation = task.ContinueWith(x => x.ToString());

        Assert.That(continuation.Result, Is.EqualTo("4"));
    }

    [Test]
    public void ContinueWith_MultipleContinuations_AllExecute()
    {
        var task = threadPool.Queue(() => 10);
        var cont1 = task.ContinueWith(x => x + 5);
        var cont2 = task.ContinueWith(x => x * 2);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(cont1.Result, Is.EqualTo(15));
            Assert.That(cont2.Result, Is.EqualTo(20));
        }
    }

    [Test]
    public void ContinueWith_AfterTaskCompleted_ContinuesImmediately()
    {
        var task = threadPool.Queue(() => 5);
        _ = task.Result;

        var continuation = task.ContinueWith(x => x * 10);
        Assert.That(continuation.Result, Is.EqualTo(50));
    }

    [Test]
    public void ContinueWith_ExceptionInContinuation_ThrowsAggregateException()
    {
        var task = threadPool.Queue(() => 5);
        var continuation = task.ContinueWith<int>(_ => throw new DivideByZeroException());

        Assert.Throws<AggregateException>(() => { _ = continuation.Result; });
    }

    [Test]
    public void ContinueWith_ThrownExceptionInSource_Rethrows()
    {
        var source = threadPool.Queue<int>(() =>
        {
            throw new DivideByZeroException();
        });
        var continuation = source.ContinueWith(x => x * x);

        Assert.Throws<AggregateException>(() => _ = continuation.Result);
    }

    [Test]
    public void ContinueWith_AfterShutdown_Throws()
    {
        var source = threadPool.Queue(() =>
        {
            Thread.Sleep(100);
            return 1;
        });
        var continuation = source.ContinueWith(x => x * x);
        threadPool.Shutdown();

        Assert.Throws<AggregateException>(() => _ = continuation.Result);
    }

    [Test]
    public void Shutdown_ThrowsOn_PendingTasks()
    {
        using var pool = new MyThreadPool(1);
        var task1 = pool.Queue(() =>
        {
            Thread.Sleep(100);
            return 1;
        });
        var task2 = pool.Queue(() =>
        {
            Thread.Sleep(100);
            return 2;
        });
        var task3 = pool.Queue(() => 3);

        pool.Shutdown();

        // elaborate way of checking that at least one of them threw an exception.
        Assert.That(
            new Func<int>[]
            {
                () => task1.Result,
                () => task2.Result,
                () => task3.Result,
            }.Any(m =>
            {
                try
                {
                    m();
                    return false;
                }
                catch (AggregateException)
                {
                    return true;
                }
            }),
            Is.True);
    }

    [Test]
    public void Queue_AfterShutdown_ThrowsInvalidOperationException()
    {
        threadPool.Shutdown();

        Assert.Throws<InvalidOperationException>(() => threadPool.Queue(() => 1));
    }

    [Test]
    public void ThreadPool_CreatesSpecifiedNumberOfThreads()
    {
        const int threadCount = 4;
        using var pool = new MyThreadPool(threadCount);
        var threadIds = new HashSet<int>();
        var tasks = new List<IMyTask<int>>();

        for (int i = 0; i < threadCount * 2; i++)
        {
            var task = pool.Queue(() =>
            {
                threadIds.Add(Environment.CurrentManagedThreadId);
                Thread.Sleep(50);
                return Environment.CurrentManagedThreadId;
            });
            tasks.Add(task);
        }

        foreach (var task in tasks)
        {
            _ = task.Result;
        }

        Assert.That(threadIds.Count, Is.GreaterThanOrEqualTo(threadCount));
    }

    [Test]
    public void Queue_DifferentTypes_WorksCorrectly()
    {
        var task1 = threadPool.Queue(() => 42);
        var task2 = threadPool.Queue(() => "hello");
        var task3 = threadPool.Queue(() => 3.14);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(task1.Result, Is.EqualTo(42));
            Assert.That(task2.Result, Is.EqualTo("hello"));
            Assert.That(task3.Result, Is.EqualTo(3.14));
        }
    }

    [Test]
    public void ContinueWith_DifferentTypes_WorksCorrectly()
    {
        var task = threadPool.Queue(() => 2 * 2);
        var stringTask = task.ContinueWith(x => x.ToString());
        var intTask = stringTask.ContinueWith(x => int.Parse(x) + 1);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(stringTask.Result, Is.EqualTo("4"));
            Assert.That(intTask.Result, Is.EqualTo(5));
        }
    }

    [Test]
    public void Queue_EmptyFunction_ReturnsDefaultValue()
    {
        var task = threadPool.Queue(() => default(int));
        Assert.That(task.Result, Is.Zero);
    }

    [Test]
    public void Queue_LongRunningTask_DoesNotBlockOtherTasks()
    {
        var startTime = DateTime.Now;
        var fastTask = threadPool.Queue(() => 1);
        var slowTask = threadPool.Queue(() =>
        {
            Thread.Sleep(200);
            return 2;
        });
        var fastTask2 = threadPool.Queue(() => 3);

        var results = new List<int> { fastTask.Result, slowTask.Result, fastTask2.Result };
        var duration = DateTime.Now - startTime;

        Assert.That(results, Contains.Item(1));
        Assert.That(results, Contains.Item(2));
        Assert.That(results, Contains.Item(3));
        Assert.That(duration.TotalMilliseconds, Is.LessThan(400));
    }
}
