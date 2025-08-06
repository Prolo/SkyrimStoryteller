using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using StoryManager.Models;

namespace StoryManagerForSkyrim
{
    public static class SpeechProcessor
    {
        public static async Task ProcessNewSpeechAsync(Story story)
        {
            var npcNames = story.Characters.Select(n => n.npc_name.ToLower()).ToList();
            var newSpeech = Database.GetLatestSpeechByNpcNames(npcNames);

            if (newSpeech.Count == 0)
            {
                Console.WriteLine("[SpeechProcessor] No new speech entries.");
                return;
            }

            //Database.LastSpeechRowId = newSpeech.Max(s => s.rowid);

            string prompt = Prompts.GenerateUpdatePromptFromSpeech(newSpeech, story.Characters);

            string responseJson;
            try
            {
                
                responseJson = await OpenAIClient.SendPromptAsync(prompt);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error calling OpenAI: " + ex.Message);
                return;
            }

            try
            {
                var updates = JsonSerializer.Deserialize<List<NPC>>(responseJson,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (updates == null || updates.Count == 0)
                {
                    Console.WriteLine("[SpeechProcessor] No updates returned by LLM.");
                    return;
                }

                foreach (var updatedNpc in updates)
                {
                    // Find the NPC in the story and update their data
                    var existingNpc = story.Characters.FirstOrDefault(n => n.npc_name.Equals(updatedNpc.npc_name, StringComparison.OrdinalIgnoreCase));
                    if (existingNpc != null)
                    {
                        existingNpc.npc_pers = updatedNpc.npc_pers;

                        Database.UpdateNpcPers(updatedNpc.npc_name, updatedNpc.npc_pers);

                        CommandQueue.Enqueue($"update_message@{updatedNpc.npc_name} has remembered something new");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error parsing update response: " + ex.Message);
            }
        }

        public static async Task GenerateNewCharactersFromSpeechAsync(Story story)
        {
            var npcNames = story.Characters.Select(n => n.npc_name.ToLower()).ToList();
            var recentSpeech = Database.GetLatestSpeechByNpcNames(npcNames);

            if (recentSpeech.Count == 0)
            {
                Console.WriteLine("[SpeechProcessor] No recent speech entries.");
                return;
            }

            string prompt = Prompts.GenerateNewCharacterPrompt(recentSpeech, story.Characters);

            string responseJson;
            try
            {
                responseJson = await OpenAIClient.SendPromptAsync(prompt);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error calling OpenAI (new characters): " + ex.Message);
                return;
            }


            try
            {
                var newCharacter = JsonSerializer.Deserialize<NPC>(responseJson,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (newCharacter == null || string.IsNullOrWhiteSpace(newCharacter.npc_name))
                {
                    Console.WriteLine("[SpeechProcessor] No new character returned.");
                    return;
                }

                story.Characters.Add(newCharacter);
                Database.InsertNpc(newCharacter);
                CommandQueue.Enqueue($"spawn_character@{newCharacter.npc_name}@{newCharacter.template_name}");
                CommandQueue.Enqueue($"update_message@{newCharacter.npc_name} has entered the scene.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error parsing new character response: " + ex.Message);
            }
        }
    }
}

