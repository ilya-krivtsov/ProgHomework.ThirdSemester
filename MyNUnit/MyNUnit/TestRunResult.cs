// <copyright file="TestRunResult.cs" company="Ilya Krivtsov">
// Copyright (c) Ilya Krivtsov. All rights reserved.
// </copyright>

namespace MyNUnit;

/// <summary>
/// Result of running a test or initialization/shutdown method.
/// </summary>
/// <param name="Status">Test status.</param>
/// <param name="TestName">Test name.</param>
/// <param name="Message">Message that was generated on test fail.</param>
/// <param name="StackTrace">Stacktrace that was generated on test fail.</param>
public record TestRunResult(TestRunStatus Status, string? TestName = null, string? Message = null, string? StackTrace = null);
