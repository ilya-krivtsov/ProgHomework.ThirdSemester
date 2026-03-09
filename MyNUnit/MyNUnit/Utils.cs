// <copyright file="Utils.cs" company="Ilya Krivtsov">
// Copyright (c) Ilya Krivtsov. All rights reserved.
// </copyright>

namespace MyNUnit;

using System.Diagnostics;
using System.Reflection;

/// <summary>
/// Utility methods.
/// </summary>
internal static class Utils
{
    /// <summary>
    /// Retrieves stack trace from <paramref name="exception"/>, so only useful data remains.
    /// </summary>
    /// <param name="method">Top-level invoked method in user code.</param>
    /// <param name="exception">Thrown exception.</param>
    /// <returns>Adjusted stack trace.</returns>
    public static string GetReasonableStackTrace(MethodInfo method, Exception exception)
    {
        var trace = new StackTrace(exception, true);
        var newFrames = trace.GetFrames().SkipWhile(x => !method.Equals(x.GetMethod()));
        if (!newFrames.Any())
        {
            return string.Empty;
        }

        if (exception is AssertionException)
        {
            newFrames = newFrames.Where(x => x.GetMethod()?.DeclaringType != typeof(Assert));
        }

        return new StackTrace(newFrames).ToString();
    }
}
