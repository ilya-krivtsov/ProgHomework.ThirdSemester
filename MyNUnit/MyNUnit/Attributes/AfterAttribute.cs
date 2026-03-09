// <copyright file="AfterAttribute.cs" company="Ilya Krivtsov">
// Copyright (c) Ilya Krivtsov. All rights reserved.
// </copyright>

namespace MyNUnit.Attributes;

/// <summary>
/// Attribute to mark methods that should be invoked after launching any test in test class.
/// Marked method is invoked after running every individual test method.
/// </summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class AfterAttribute : Attribute
{
}
