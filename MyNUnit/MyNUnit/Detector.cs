// <copyright file="Detector.cs" company="Ilya Krivtsov">
// Copyright (c) Ilya Krivtsov. All rights reserved.
// </copyright>

namespace MyNUnit;

using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using MyNUnit.Attributes;

/// <summary>
/// Finds test classes in assembly.
/// </summary>
public class Detector
{
    private readonly Assembly assembly;

    /// <summary>
    /// Initializes a new instance of the <see cref="Detector"/> class.
    /// </summary>
    /// <param name="assembly">Assembly to find test collections in.</param>
    public Detector(Assembly assembly)
    {
        this.assembly = assembly;
    }

    /// <summary>
    /// Finds all classes that contain tests methods and groups tests in them to <see cref="TestCollection"/>.
    /// </summary>
    /// <returns>An <see cref="IEnumerable{TestCollection}"/> of all tests collections in assembly.</returns>
    public IEnumerable<TestCollection> FindTests()
    {
        foreach (var type in assembly.GetExportedTypes())
        {
            if (type.IsGenericTypeDefinition)
            {
                continue;
            }

            if (TryFindTests(type, out var collection))
            {
                yield return collection;
            }
        }
    }

    private static bool TryFindTests(Type type, [MaybeNullWhen(false)] out TestCollection collection)
    {
        var testMethods = new List<MethodInfo>();
        foreach (var method in GetNonGenericPublicInvokeableMethods(type, BindingFlags.Instance))
        {
            Debug.Assert(!method.IsStatic, "should be instance method");

            if (CheckAttributeAndParameterless<TestAttribute>(method))
            {
                testMethods.Add(method);
            }
        }

        if (testMethods.Count == 0)
        {
            collection = null;
            return false;
        }

        var beforeClassMethods = new List<MethodInfo>();
        var afterClassMethods = new List<MethodInfo>();
        foreach (var method in GetNonGenericPublicInvokeableMethods(type, BindingFlags.Static))
        {
            Debug.Assert(method.IsStatic, "should be static");

            if (CheckAttributeAndParameterless<BeforeClassAttribute>(method))
            {
                beforeClassMethods.Add(method);
            }

            if (CheckAttributeAndParameterless<AfterClassAttribute>(method))
            {
                afterClassMethods.Add(method);
            }
        }

        var beforeMethods = new List<MethodInfo>();
        var afterMethods = new List<MethodInfo>();
        foreach (var method in GetNonGenericPublicInvokeableMethods(type, BindingFlags.Instance))
        {
            Debug.Assert(!method.IsStatic, "should be instance");

            if (CheckAttributeAndParameterless<BeforeAttribute>(method))
            {
                beforeMethods.Add(method);
            }

            if (CheckAttributeAndParameterless<AfterAttribute>(method))
            {
                afterMethods.Add(method);
            }
        }

        var tests = new List<Test>();
        foreach (var testMethod in testMethods)
        {
            var expectedException = testMethod.GetCustomAttribute<TestAttribute>(true)?.ExpectedException;
            if (expectedException != null && !expectedException.IsAssignableTo(typeof(Exception)))
            {
            }

            var ignoredAttribute = testMethod.GetCustomAttribute<IgnoreAttribute>(true);
            var ignored = ignoredAttribute != null;
            var ignoreReason = ignoredAttribute?.Reason;

            var info = new TestInfo(expectedException, ignored, ignoreReason);
            Debug.Assert(testMethod.ReflectedType != null, "should not be null");
            tests.Add(new(info, testMethod.ReflectedType, testMethod, beforeMethods, afterMethods));
        }

        collection = new(type.Name, tests, beforeClassMethods, afterClassMethods);

        return true;
    }

    private static IEnumerable<MethodInfo> GetNonGenericPublicInvokeableMethods(Type type, BindingFlags flags)
    {
        foreach (var method in type.GetMethods(flags | BindingFlags.Public | BindingFlags.InvokeMethod))
        {
            if (method.IsGenericMethod)
            {
                continue;
            }

            Debug.Assert(!method.IsConstructor, "should be non-constructor");
            Debug.Assert(method.IsPublic, "should be public");
            yield return method;
        }
    }

    private static bool CheckAttributeAndParameterless<T>(MethodInfo method)
        where T : Attribute
        => method.GetCustomAttribute<T>(true) != null && method.GetParameters().Length == 0;
}
