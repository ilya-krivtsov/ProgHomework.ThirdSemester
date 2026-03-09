// <copyright file="IgnoreAttribute.cs" company="Ilya Krivtsov">
// Copyright (c) Ilya Krivtsov. All rights reserved.
// </copyright>

namespace MyNUnit.Attributes;

/// <summary>
/// Attribute to mark test methods that should be ignored, overrides <see cref="TestAttribute"/>.
/// </summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class IgnoreAttribute : Attribute
{
    /// <summary>
    /// Initializes a new instance of the <see cref="IgnoreAttribute"/> class.
    /// </summary>
    /// <param name="reason">Reason why test is ignored.</param>
    public IgnoreAttribute(string? reason = null)
    {
        Reason = reason;
    }

    /// <summary>
    /// Gets ignore reason.
    /// </summary>
    public string? Reason { get; }
}
