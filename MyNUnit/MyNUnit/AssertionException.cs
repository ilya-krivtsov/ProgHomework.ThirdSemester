// <copyright file="AssertionException.cs" company="Ilya Krivtsov">
// Copyright (c) Ilya Krivtsov. All rights reserved.
// </copyright>

namespace MyNUnit;

/// <summary>
/// Exception that is thrown when assertion in <see cref="Assert"/> fails.
/// </summary>
public class AssertionException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AssertionException"/> class.
    /// </summary>
    internal AssertionException()
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="AssertionException"/> class.
    /// </summary>
    /// <param name="message">Assertion message.</param>
    internal AssertionException(string? message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="AssertionException"/> class.
    /// </summary>
    /// <param name="message">Assertion message.</param>
    /// <param name="inner">Inner exception.</param>
    internal AssertionException(string? message, Exception? inner)
        : base(message, inner)
    {
    }
}
