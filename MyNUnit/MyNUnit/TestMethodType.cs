// <copyright file="TestMethodType.cs" company="Ilya Krivtsov">
// Copyright (c) Ilya Krivtsov. All rights reserved.
// </copyright>

namespace MyNUnit;

/// <summary>
/// Type of currently running.
/// </summary>
public enum TestMethodType
{
    /// <summary>
    /// Test successfully ended; no exceptions were thrown, or thrown exception was expected.
    /// </summary>
    StaticInitialization,

    /// <summary>
    /// Test threw an exception, or didn't throw any despite being expected to.
    /// </summary>
    TestInitialization,

    /// <summary>
    /// Test was skipped.
    /// </summary>
    Test,

    /// <summary>
    /// Initialization method threw an exception.
    /// </summary>
    TestShutdown,

    /// <summary>
    /// Shutdown method threw an exception.
    /// </summary>
    StaticShutdown,

    /// <summary>
    /// Invalid test data was provided.
    /// </summary>
    InvalidTestData,
}
