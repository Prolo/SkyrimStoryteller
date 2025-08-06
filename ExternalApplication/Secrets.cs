using System;
using System.IO;

namespace StoryManagerForSkyrim
{
    public static class Secrets
    {
        public static string GetOpenAIApiKey()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string path = Path.Combine(baseDir, "openai_key.txt");

            if (!File.Exists(path))
                throw new FileNotFoundException($"OpenAI key file not found at: {path}");

            return File.ReadAllText(path).Trim();
        }
    }
}