// <copyright file="Test.cs" company="Ilya Krivtsov">
// Copyright (c) Ilya Krivtsov. All rights reserved.
// </copyright>

namespace MyNUnit;

using System.Diagnostics;
using System.Reflection;
using MyNUnit.Attributes;

/// <summary>
/// Represents individual test.
/// </summary>
public class Test
{
    private readonly TestInfo info;
    private readonly Type type;
    private readonly MethodInfo test;
    private readonly IEnumerable<MethodInfo> before;
    private readonly IEnumerable<MethodInfo> after;
    private readonly string name;

    /// <summary>
    /// Initializes a new instance of the <see cref="Test"/> class.
    /// </summary>
    /// <param name="info">Information about test.</param>
    /// <param name="type">Type that contains <paramref name="test"/> method.</param>
    /// <param name="test">Test method to run.</param>
    /// <param name="before">Methods to run before <paramref name="test"/>.</param>
    /// <param name="after">Methods to run after <paramref name="test"/>.</param>
    public Test(TestInfo info, Type type, MethodInfo test, IEnumerable<MethodInfo> before, IEnumerable<MethodInfo> after)
    {
        this.info = info;
        this.type = type;
        this.test = test;
        this.before = before;
        this.after = after;
        name = $"{type.FullName}::{test.Name}";
    }

    /// <summary>
    /// Gets test name.
    /// </summary>
    public string Name => name;

    /// <summary>
    /// Runs [Before] method (if any), all tests in collection and [After] method (if any).
    /// </summary>
    /// <returns>Run result.</returns>
    public TestRunResult Run()
    {
        if (info.Ignored)
        {
            return new(TestRunStatus.Skipped, Name, info.IgnoreReason);
        }

        object? instance;
        instance = Activator.CreateInstance(type);
        Debug.Assert(instance != null, "should not be null");
        foreach (var beforeMethod in before)
        {
            try
            {
                beforeMethod.Invoke(instance, null);
            }
            catch (Exception ex)
            {
                return new(TestRunStatus.FailedInitialization, Name, ex.Message, Utils.GetReasonableStackTrace(beforeMethod, ex));
            }
        }

        Exception? thrownException = null;
        try
        {
            test.Invoke(instance, null);
        }
        catch (Exception e)
        {
            thrownException = e;
        }

        foreach (var afterMethod in after)
        {
            try
            {
                afterMethod.Invoke(instance, null);
            }
            catch (Exception ex)
            {
                return new(TestRunStatus.FailedShutdown, Name, ex.Message, Utils.GetReasonableStackTrace(afterMethod, ex));
            }
        }

        bool testSuccessful;
        var message = thrownException?.Message;
        if (info.ExpectedException == null)
        {
            testSuccessful = thrownException == null;
        }
        else
        {
            testSuccessful = thrownException != null && info.ExpectedException.IsAssignableFrom(thrownException.GetType());
            message ??= testSuccessful ? null : "An exception was expected to be thrown, but it actually wasn't thrown";
        }

        var stackTrace = testSuccessful || thrownException == null ? null : Utils.GetReasonableStackTrace(test, thrownException);

        return new(testSuccessful ? TestRunStatus.Ok : TestRunStatus.Failed, Name, message, stackTrace);
    }
}
