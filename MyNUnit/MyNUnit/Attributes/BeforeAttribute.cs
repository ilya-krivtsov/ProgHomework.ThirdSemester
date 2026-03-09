// <copyright file="BeforeAttribute.cs" company="Ilya Krivtsov">
// Copyright (c) Ilya Krivtsov. All rights reserved.
// </copyright>

namespace MyNUnit.Attributes;

/// <summary>
/// Attribute to mark methods that should be invoked before launching any test in test class.
/// </summary>
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false)]
public class BeforeAttribute : Attribute
{
}
