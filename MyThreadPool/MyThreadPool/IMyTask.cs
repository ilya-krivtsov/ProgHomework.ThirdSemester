// <copyright file="IMyTask.cs" company="Ilya Krivtsov">
// Copyright (c) Ilya Krivtsov. All rights reserved.
// </copyright>

namespace MyThreadPool;

/// <summary>
/// Represents task to be queued by <see cref="MyThreadPool"/>.
/// </summary>
/// <typeparam name="TResult">Result type of task execution.</typeparam>
public interface IMyTask<TResult>
{
    /// <summary>
    /// Gets a value indicating whether task has completed.
    /// </summary>
    bool IsCompleted { get; }

    /// <summary>
    /// Gets result of task execution, if result isn't calculated yet,
    /// blocks caller thread and waits for task to be completed.
    /// </summary>
    /// <exception cref="AggregateException">Thrown when the task threw an exception.</exception>
    TResult Result { get; }

    /// <summary>
    /// Create a new <see cref="IMyTask{TNewResult}"/> that will be calculated after this task execution with its result.
    /// </summary>
    /// <typeparam name="TNewResult">Result type of continuation execution.</typeparam>
    /// <param name="func">Continuation function.</param>
    /// <returns>New <see cref="IMyTask{TNewResult}"/> to be executed as continuation.</returns>
    IMyTask<TNewResult> ContinueWith<TNewResult>(Func<TResult, TNewResult> func);
}
