// <copyright file="TestInfo.cs" company="Ilya Krivtsov">
// Copyright (c) Ilya Krivtsov. All rights reserved.
// </copyright>

namespace MyNUnit;

using System.Reflection;
using MyNUnit.Attributes;

/// <summary>
/// Information about test.
/// </summary>
public class TestInfo
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TestInfo"/> class.
    /// </summary>
    /// <param name="expectedException">
    /// Exception type that is expected to be thrown during test run, or null, if test should not throw any.
    /// <paramref name="expectedException"/> must derive from <see cref="Exception"/>, or else test will fail at runtime.
    /// </param>
    /// <param name="ignored">Whether to ignore test.</param>
    /// <param name="ignoreReason">Reason why test is ignored.</param>
    public TestInfo(Type? expectedException = null, bool ignored = false, string? ignoreReason = null)
    {
        if (expectedException != null && !expectedException.IsAssignableTo(typeof(Exception)))
        {
            throw new ArgumentException(
                    $"{nameof(TestAttribute.ExpectedException)} parameter of {nameof(TestAttribute)} must be inherited from the {nameof(Exception)} type",
                    nameof(expectedException));
        }

        if (!ignored && ignoreReason != null)
        {
            throw new ArgumentException($"Test is not ignored but the {nameof(ignoreReason)} was provided", nameof(ignoreReason));
        }

        ExpectedException = expectedException;
        Ignored = ignored;
        IgnoreReason = ignoreReason;
    }

    /// <summary>
    /// Gets <see cref="Exception"/> that is expected to be thrown by test method, if any.
    /// </summary>
    public Type? ExpectedException { get; }

    /// <summary>
    /// Gets a value indicating whether this test is ignored.
    /// </summary>
    public bool Ignored { get; }

    /// <summary>
    /// Gets reason for test being ignored, if any (<see langword="null"/> if <see cref="Ignored"/> is <see langword="true"/>).
    /// </summary>
    public string? IgnoreReason { get; }
}
