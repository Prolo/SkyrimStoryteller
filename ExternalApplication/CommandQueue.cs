using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace StoryManagerForSkyrim
{
    public static class CommandQueue
    {
        private static readonly Queue<string> queue = new Queue<string>();
        private static readonly string baseDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                                                              "My Games", "Skyrim Special Edition");
        private static readonly string tempPath = Path.Combine(baseDir, "storymgr_command.tmp");
        private static readonly string finalPath = Path.Combine(baseDir, "storymgr_command.txt");

        private static bool isRunning = false;

        public static void Enqueue(string command)
        {
            queue.Enqueue(command);
        }

        public static void StartDispatcher()
        {
            if (isRunning) return;

            isRunning = true;
            _ = Task.Run(async () =>
            {
                while (true)
                {
                    try
                    {
                        if (queue.Count > 0 && !File.Exists(finalPath))
                        {
                            string command = queue.Dequeue();

                            File.WriteAllText(tempPath, command);
                            if (File.Exists(finalPath)) File.Delete(finalPath);
                            File.Move(tempPath, finalPath);
                            Console.WriteLine($"[Queue Dispatch] Command written: {command}");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[Queue Error] {ex.Message}");
                    }

                    await Task.Delay(1000); // 1-second polling
                }
            });
        }
    }
}