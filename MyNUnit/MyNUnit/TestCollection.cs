// <copyright file="TestCollection.cs" company="Ilya Krivtsov">
// Copyright (c) Ilya Krivtsov. All rights reserved.
// </copyright>

namespace MyNUnit;

using System.Reflection;

/// <summary>
/// Represents class that contains tests.
/// </summary>
public class TestCollection
{
    private readonly IEnumerable<Test> tests;
    private readonly IEnumerable<MethodInfo> beforeClass;
    private readonly IEnumerable<MethodInfo> afterClass;

    /// <summary>
    /// Initializes a new instance of the <see cref="TestCollection"/> class.
    /// </summary>
    /// <param name="name">Test collection name.</param>
    /// <param name="tests">Tests to run.</param>
    /// <param name="beforeClass">Methods to run before eny of the <paramref name="tests"/>.</param>
    /// <param name="afterClass">Methods to run after all <paramref name="tests"/> have completed.</param>
    public TestCollection(string name, IEnumerable<Test> tests, IEnumerable<MethodInfo> beforeClass, IEnumerable<MethodInfo> afterClass)
    {
        Name = name;
        this.tests = tests;
        this.beforeClass = beforeClass;
        this.afterClass = afterClass;
    }

    /// <summary>
    /// Gets name for the test collection.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Runs [BeforeClass] method (if any), all tests in the collection and [AfterClass] method (if any).
    /// </summary>
    /// <param name="preTestHook">An <see cref="Action{Test}"/>.</param>
    /// <param name="postTestHook">An <see cref="Action{Test}"/>.</param>
    /// <returns>Run result.</returns>
    ///// !!!:FIXME: Action{Test} in param doc turns into Action<in T> !!!
    public TestCollectionRunResult Run(Action<Test>? preTestHook = null, Action<Test, TestRunResult>? postTestHook = null)
    {
        foreach (var beforeMethod in beforeClass)
        {
            try
            {
                beforeMethod.Invoke(null, null);
            }
            catch (Exception ex)
            {
                return new(false, [], new(TestRunStatus.FailedInitialization, Utils.GetReasonableStackTrace(beforeMethod, ex)), new(TestRunStatus.FailedShutdown));
            }
        }

        var testResults = new List<TestRunResult>();
        foreach (var test in tests)
        {
            preTestHook?.Invoke(test);
            var result = test.Run();
            postTestHook?.Invoke(test, result);
            testResults.Add(result);
        }

        foreach (var afterMethod in afterClass)
        {
            try
            {
                afterMethod.Invoke(null, null);
            }
            catch (Exception ex)
            {
                return new(false, [], new(TestRunStatus.Ok), new(TestRunStatus.FailedInitialization, Utils.GetReasonableStackTrace(afterMethod, ex)));
            }
        }

        return new(true, testResults, new(TestRunStatus.Ok), new(TestRunStatus.Ok));
    }
}
