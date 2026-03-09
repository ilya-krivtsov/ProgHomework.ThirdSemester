// <copyright file="AfterClassAttribute.cs" company="Ilya Krivtsov">
// Copyright (c) Ilya Krivtsov. All rights reserved.
// </copyright>

namespace MyNUnit.Attributes;

/// <summary>
/// Attribute to mark static methods that should be invoked after running all tests in test class.
/// Invokes marked method once in test run.
/// </summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class AfterClassAttribute : Attribute
{
}
