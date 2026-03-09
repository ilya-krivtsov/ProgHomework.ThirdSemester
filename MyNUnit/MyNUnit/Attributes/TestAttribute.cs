// <copyright file="TestAttribute.cs" company="Ilya Krivtsov">
// Copyright (c) Ilya Krivtsov. All rights reserved.
// </copyright>

namespace MyNUnit.Attributes;

/// <summary>
/// Attribute to mark test methods.
/// </summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class TestAttribute : Attribute
{
    /// <summary>
    /// Initializes a new instance of the <see cref="TestAttribute"/> class.
    /// </summary>
    /// <param name="expectedException">Type of the exception that is expected to be thrown during test, or null if test should not throw any.</param>
    public TestAttribute(Type? expectedException = null)
    {
        ExpectedException = expectedException;
    }

    /// <summary>
    /// Gets expected exception type.
    /// </summary>
    public Type? ExpectedException { get; }
}
