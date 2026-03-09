// <copyright file="TestRunStatus.cs" company="Ilya Krivtsov">
// Copyright (c) Ilya Krivtsov. All rights reserved.
// </copyright>

namespace MyNUnit;

/// <summary>
/// Status of test run.
/// </summary>
public enum TestRunStatus
{
    /// <summary>
    /// Test successfully ended; no exceptions were thrown, or thrown exception was expected.
    /// </summary>
    // TODO: find restricted enum
    Ok,

    /// <summary>
    /// Test threw an exception, or didn't throw any despite being expected to.
    /// </summary>
    Failed,

    /// <summary>
    /// Test was skipped.
    /// </summary>
    Skipped,

    /// <summary>
    /// Initialization method threw an exception.
    /// </summary>
    FailedInitialization,

    /// <summary>
    /// Shutdown method threw an exception.
    /// </summary>
    FailedShutdown,
}
