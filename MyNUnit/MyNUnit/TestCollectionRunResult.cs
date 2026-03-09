// <copyright file="TestCollectionRunResult.cs" company="Ilya Krivtsov">
// Copyright (c) Ilya Krivtsov. All rights reserved.
// </copyright>

namespace MyNUnit;

/// <summary>
/// Result of <see cref="TestCollection.Run"/>.
/// </summary>
/// <param name="Success">Whether all test either passed or had been skipped, and initialization and shutdown were successfull.</param>
/// <param name="TestResults">Results of all tests in the <see cref="TestCollection"/>.</param>
/// <param name="StaticInitializationResult">Result of running inititalization methods in <see cref="TestCollection"/>.</param>
/// <param name="StaticShutdownResult">Result of running shutdown methods in <see cref="TestCollection"/>.</param>
public record TestCollectionRunResult(
    bool Success,
    IEnumerable<TestRunResult> TestResults,
    TestRunResult StaticInitializationResult,
    TestRunResult StaticShutdownResult);
