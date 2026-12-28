using System;
using System.Diagnostics;
using System.Threading;

namespace WowPacketParser.Misc
{
    /// <summary>
    /// A program which runs the parser wants no result any more once it is closed, or crashed.
    /// </summary>
    public static class ParentProcess
    {
        /// <summary>Held while a file is written which must not be left half done.</summary>
        public static readonly Lock OutputLock = new();

        /// <summary>Ends the parser together with the process.</summary>
        public static void ExitTogetherWith(int processId)
        {
            new Thread(() =>
            {
                try
                {
                    using var parent = Process.GetProcessById(processId);
                    parent.WaitForExit();
                }
                catch (ArgumentException)
                {
                    // it is closed already
                }

                lock (OutputLock)
                    Environment.Exit(1);
            }) { IsBackground = true, Name = "Parent process" }.Start();
        }
    }
}
