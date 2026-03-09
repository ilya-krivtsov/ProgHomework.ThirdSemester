// <copyright file="BeforeClassAttribute.cs" company="Ilya Krivtsov">
// Copyright (c) Ilya Krivtsov. All rights reserved.
// </copyright>

namespace MyNUnit.Attributes;

/// <summary>
/// Attribute to mark static methods that should be invoked before launching first test in test class.
/// Invokes marked method once in test run.
/// </summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class BeforeClassAttribute : Attribute
{
}
