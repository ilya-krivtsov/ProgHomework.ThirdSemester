// <copyright file="Runner.cs" company="Ilya Krivtsov">
// Copyright (c) Ilya Krivtsov. All rights reserved.
// </copyright>

namespace MyNUnit;

using System.Diagnostics;

/// <summary>
/// Runs tests.
/// </summary>
public class Runner
{
    private readonly TestCollection collection;

    /// <summary>
    /// Initializes a new instance of the <see cref="Runner"/> class.
    /// </summary>
    /// <param name="collection"><see cref="TestCollection"/> to run.</param>
    public Runner(TestCollection collection)
    {
        this.collection = collection;
    }

    /// <summary>
    /// Runs tests, measures time, and writes results to <paramref name="writer"/>.
    /// </summary>
    /// <param name="writer"><see cref="TextWriter"/> to write results to.</param>
    /// <param name="sync"><see cref="Lock"/> to lock on while writing to <paramref name="writer"/>.</param>
    /// <returns>Whether tests have been completed successfully.</returns>
    public bool Run(TextWriter writer, Lock sync)
    {
        SyncWrite(sync, () => writer.WriteLine($"Running tests in {collection.Name}"));
        var result = collection.Run(
        test =>
        {
            SyncWrite(sync, () => writer.WriteLine($"Running test {test.Name}"));
        },
        (test, result) =>
        {
            SyncWrite(
            sync,
            () =>
            writer.WriteLine($"{test.Name}: {result.Status switch
            {
                TestRunStatus.Ok => $"OK",
                TestRunStatus.Failed => $"FAIL",
                TestRunStatus.FailedInitialization => $"Some [Before] method has thrown an exception",
                TestRunStatus.FailedShutdown => $"Some [After] method has thrown an exception",
                TestRunStatus.Skipped => $"SKIPPED",
                _ => throw new Exception($"Unknown result status {result.Status}"),
            }}"));
        });

        if (result.Success)
        {
            SyncWrite(sync, () => writer.WriteLine("All tests either have passed or been skipped"));
            return true;
        }

        SyncWrite(
        sync,
        () =>
        {
            writer.WriteLine("Some test has failed, or during initialization/shutdown an exception was thrown");
            if (result.StaticInitializationResult.Status != TestRunStatus.Ok)
            {
                Debug.Assert(result.StaticInitializationResult.Status == TestRunStatus.FailedInitialization, "should be either ok or failed init");
                WriteFail(writer, "[BeforeClass]", result.StaticInitializationResult);
            }

            foreach (var testResult in result.TestResults)
            {
                if (testResult.Status is not (TestRunStatus.Ok or TestRunStatus.Skipped))
                {
                    if (testResult.Status == TestRunStatus.FailedInitialization)
                    {
                        WriteFail(writer, "[Before]", testResult);
                    }

                    if (testResult.Status == TestRunStatus.Failed)
                    {
                        Debug.Assert(testResult.TestName != null, "should be non-null");
                        WriteFail(writer, testResult.TestName, testResult);
                    }

                    if (testResult.Status == TestRunStatus.FailedShutdown)
                    {
                        WriteFail(writer, "[After]", testResult);
                    }
                }
            }

            if (result.StaticShutdownResult.Status != TestRunStatus.Ok)
            {
                Debug.Assert(result.StaticInitializationResult.Status == TestRunStatus.FailedInitialization, "should be either ok or failed shutdown");
                WriteFail(writer, "[AfterClass]", result.StaticShutdownResult);
            }
        });
        return false;
    }

    private static void WriteFail(TextWriter writer, string failPoint, TestRunResult result)
    {
        writer.WriteLine($"[{failPoint}] has failed:");
        Debug.Assert(result.Message != null, "should be non-null");

        // TODO: find out how Exception.ToString() works
        writer.WriteLine(result.Message);
        writer.WriteLine(result.StackTrace);
    }

    private static void SyncWrite(Lock sync, Action writeAction)
    {
        lock (sync)
        {
            writeAction();
        }
    }
}
