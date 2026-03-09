// <copyright file="Assert.cs" company="Ilya Krivtsov">
// Copyright (c) Ilya Krivtsov. All rights reserved.
// </copyright>

namespace MyNUnit;

using System.Diagnostics;
using System.Numerics;
using System.Reflection;

/// <summary>
/// Utility class for assertions.
/// </summary>
public static class Assert
{
    private enum Comparison
    {
        Less,
        LessOrEqual,
        Equal,
        NotEqual,
        Greater,
        GreaterOrEqual,
    }

    /// <summary>
    /// Checks if <paramref name="expected"/> is equal to <paramref name="actual"/>, and throws <see cref="AssertionException"/> if check fails.
    /// </summary>
    /// <typeparam name="T">Type of the compared values.</typeparam>
    /// <param name="expected">Expected value.</param>
    /// <param name="actual">Actual value.</param>
    public static void Equal<T>(T expected, T actual)
        where T : IEquatable<T>
    {
        Compare(expected, actual, Comparison.Equal);
    }

    /// <summary>
    /// Checks if <paramref name="expected"/> is not equal to <paramref name="actual"/>, and throws <see cref="AssertionException"/> if check fails.
    /// </summary>
    /// <typeparam name="T">Type of the compared values.</typeparam>
    /// <param name="expected">Expected value.</param>
    /// <param name="actual">Actual value.</param>
    public static void NotEqual<T>(T expected, T actual)
        where T : IEquatable<T>
    {
        Compare(expected, actual, Comparison.NotEqual);
    }

    /// <summary>
    /// Checks if <paramref name="value"/> is less than <paramref name="compareBase"/>, and throws <see cref="AssertionException"/> if check fails.
    /// </summary>
    /// <typeparam name="T">Type of the compared values.</typeparam>
    /// <param name="compareBase">Value to check against.</param>
    /// <param name="value">Value to compare to <paramref name="compareBase"/>.</param>
    public static void Less<T>(T compareBase, T value)
        where T : IComparable<T>
    {
        Compare(compareBase, value, Comparison.Less);
    }

    /// <summary>
    /// Checks if <paramref name="value"/> is less than or equal to <paramref name="compareBase"/>, and throws <see cref="AssertionException"/> if check fails.
    /// </summary>
    /// <typeparam name="T">Type of the compared values.</typeparam>
    /// <param name="compareBase">Value to check against.</param>
    /// <param name="value">Value to compare to <paramref name="compareBase"/>.</param>
    public static void LessOrEqual<T>(T compareBase, T value)
        where T : IComparable<T>
    {
        Compare(compareBase, value, Comparison.LessOrEqual);
    }

    /// <summary>
    /// Checks if <paramref name="value"/> is greater than or equal to <paramref name="compareBase"/>, and throws <see cref="AssertionException"/> if check fails.
    /// </summary>
    /// <typeparam name="T">Type of the compared values.</typeparam>
    /// <param name="compareBase">Value to check against.</param>
    /// <param name="value">Value to compare to <paramref name="compareBase"/>.</param>
    public static void GreaterOrEqual<T>(T compareBase, T value)
        where T : IComparable<T>
    {
        Compare(compareBase, value, Comparison.GreaterOrEqual);
    }

    /// <summary>
    /// Checks if <paramref name="value"/> is greater than to <paramref name="compareBase"/>, and throws <see cref="AssertionException"/> if check fails.
    /// </summary>
    /// <typeparam name="T">Type of the compared values.</typeparam>
    /// <param name="compareBase">Value to check against.</param>
    /// <param name="value">Value to compare to <paramref name="compareBase"/>.</param>
    public static void Greater<T>(T compareBase, T value)
        where T : IComparable<T>
    {
        Compare(compareBase, value, Comparison.Greater);
    }

    /// <summary>
    /// Checks if <paramref name="value"/> is <see langword="true"/>, and throws <see cref="AssertionException"/> if check fails.
    /// </summary>
    /// <param name="value">Value to check.</param>
    public static void IsTrue(bool value)
    {
        CheckBool(value, true);
    }

    /// <summary>
    /// Checks if <paramref name="value"/> is <see langword="false"/>, and throws <see cref="AssertionException"/> if check fails.
    /// </summary>
    /// <param name="value">Value to check.</param>
    public static void IsFalse(bool value)
    {
        CheckBool(value, false);
    }

    /// <summary>
    /// Runs <paramref name="action"/> and checks whether an exception was thrown, and its type.
    /// Throws <see cref="AssertionException"/> if no exception was thrown or if exception does not derive from <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">Expected exception type.</typeparam>
    /// <param name="action">Action that is expected to throw an exception.</param>
    /// <exception cref="AssertionException">No exception is thrown or thrown exception does not derive from <typeparamref name="T"/>.</exception>
    public static void ShouldThrow<T>(Action action)
        where T : Exception
    {
        try
        {
            action();
        }
        catch (T)
        {
            // caught expected exception, do nothing
            return;
        }
        catch (Exception e)
        {
            throw new AssertionException($"Expected exception type is {typeof(T)}, but was actually {e.GetType()}", e);
        }

        throw new AssertionException($"{typeof(T)} was expected to be thrown, but hasn't been actually thrown");
    }

    private static void Compare<T>(T left, T right, Comparison comparison)
    {
        Debug.Assert(Enum.IsDefined(comparison), "should be defined");

        bool comparisonResult;
        if (comparison == Comparison.Equal || comparison == Comparison.NotEqual)
        {
            Debug.Assert(left is IEquatable<T>, "should be IEquatable<T>");
            Debug.Assert(right is IEquatable<T>, "should be IEquatable<T>");

            var equal = ((IEquatable<T>)left).Equals(right);
            comparisonResult = comparison == Comparison.Equal ? equal : !equal;
        }
        else
        {
            Debug.Assert(left is IComparable<T>, "should be IComparable<T>");
            Debug.Assert(right is IComparable<T>, "should be IComparable<T>");

            var compareResult = ((IComparable<T>)left).CompareTo(right);
            comparisonResult = comparison switch
            {
                Comparison.Less => compareResult < 0,
                Comparison.LessOrEqual => compareResult <= 0,
                Comparison.GreaterOrEqual => compareResult >= 0,
                Comparison.Greater => compareResult > 0,
                _ => false,
            };
        }

        if (comparisonResult)
        {
            return;
        }

        // check failed
        var compareSign = comparison switch
        {
            Comparison.Less => "<",
            Comparison.LessOrEqual => "<=",
            Comparison.Equal => "==",
            Comparison.NotEqual => "!=",
            Comparison.GreaterOrEqual => ">=",
            Comparison.Greater => ">",
            _ => null,
        };

        throw new AssertionException($"Assertion {left} {compareSign} {right} failed");
    }

    private static void CheckBool(bool value, bool shouldBe)
    {
        throw new AssertionException($"Assertion failed: value was expected to be {shouldBe}, but actually was {value}");
    }
}
