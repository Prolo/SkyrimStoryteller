using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using StoryManager.Models;

namespace StoryManagerForSkyrim
{
    class Program
    {
        static async Task Main(string[] args)
        {
            bool exitRequested = false;
            bool dbConnected = false;
            bool openAIConnected = false;

            Story story = new Story();

            // Start command queue dispatcher
            CommandQueue.StartDispatcher();

            // Test database connection
            try { Database.TestConnection(); dbConnected = true; } catch { dbConnected = false; }

            // Test OpenAI connection
            try
            {
                string test = await OpenAIClient.TestMinimalCallAsync();
                openAIConnected = test?.ToLower().Contains("ok") == true;
            }
            catch { openAIConnected = false; }

            while (!exitRequested)
            {
                Console.Clear();
                Console.WriteLine("=== Story Manager for Skyrim ===");
                Console.WriteLine(dbConnected ? "[Database Connected]" : "[Database Connection Failed]");
                Console.WriteLine(openAIConnected ? "[OpenAI Connected]" : "[OpenAI Connection Failed]");
                Console.WriteLine("2. Story Manager Mode");
                Console.WriteLine("1. Generate Characters");
                Console.WriteLine("0. Exit");
                Console.Write("Select an option: ");

                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        await GenerateCharacters();
                        break;
                    case "2":
                        await RunStoryManagerMode(story);
                        break;
                    case "0":
                        exitRequested = true;
                        break;
                    default:
                        Console.WriteLine("Invalid option. Press any key to continue...");
                        Console.ReadKey();
                        break;
                }
            }

            Console.WriteLine("Exiting Story Manager...");
        }

        static async Task GenerateCharacters()
        {
            string baseDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                                          "My Games", "Skyrim Special Edition");
            string jsonPath = Path.Combine(baseDir, "generated_characters.json");

            try
            {
                string json = await OpenAIClient.GenerateCharacterJsonAsync();
                File.WriteAllText(jsonPath, json);

                List<NPC> npcs = JsonParsers.ParseNpcArray(json);
                if (npcs == null || npcs.Count == 0)
                {
                    Console.WriteLine("No NPCs parsed from JSON.");
                    return;
                }

                foreach (var npc in npcs)
                {
                    Database.InsertNpc(npc);
                    Console.WriteLine($"Inserted {npc.npc_name} into database.");
                    CommandQueue.Enqueue($"spawn_character@{npc.npc_name}@{npc.template_name}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error generating characters: " + ex.Message);
            }
            finally
            {
                if (File.Exists(jsonPath))
                {
                    try
                    {
                        File.Delete(jsonPath);
                        Console.WriteLine("Temporary JSON file deleted.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Failed to delete temporary JSON file: " + ex.Message);
                    }
                }
            }

            Console.WriteLine("All characters handled. Press any key to return to menu.");
            Console.ReadKey();
        }

        static async Task RunStoryManagerMode(Story story)
        {
            Console.Clear();
            Console.WriteLine("=== Story Manager Mode ===");

            string baseDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                                          "My Games", "Skyrim Special Edition");
            string jsonPath = Path.Combine(baseDir, "generated_story.json");

            try
            {
                string storyJson = await OpenAIClient.GenerateStoryJsonAsync();
                File.WriteAllText(jsonPath, storyJson);

                story = JsonParsers.ParseStory(storyJson);
                Console.WriteLine($"Story: {story.StoryTitle}\n");
                Console.WriteLine(story.StoryIntro + "\n");

                foreach (var npc in story.Characters)
                {
                    Database.InsertNpc(npc);
                    Console.WriteLine($"Inserted {npc.npc_name}");
                    CommandQueue.Enqueue($"spawn_character@{npc.npc_name}@{npc.template_name}");
                }

                CommandQueue.Enqueue($"display_message@{story.StoryTitle}@{story.StoryIntro}");
                Console.WriteLine($"Inserted message: {story.StoryTitle} + intro");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error generating story: " + ex.Message);
                Console.ReadKey();
                return;
            }

            Console.WriteLine("[Initial story complete] Starting 30-second loop. Press Ctrl+C to exit.\n");

            bool toggle = false;

            while (true)
            {
                try
                {
                    Console.WriteLine($"[Tick] {DateTime.Now}");

                    if (toggle)
                    {
                        await SpeechProcessor.GenerateNewCharactersFromSpeechAsync(story);
                    }
                    else
                    {
                        await SpeechProcessor.ProcessNewSpeechAsync(story);
                    }

                    toggle = !toggle;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error during loop: " + ex.Message);
                }

                await Task.Delay(30000);
            }
        }
    }
}
