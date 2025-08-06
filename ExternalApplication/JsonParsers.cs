using System;
using System.Collections.Generic;
using System.Text.Json;
using StoryManager.Models;

namespace StoryManagerForSkyrim
{
    public static class JsonParsers
    {
        public static List<NPC> ParseNpcArray(string json)
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                return JsonSerializer.Deserialize<List<NPC>>(json, options)
                       ?? throw new Exception("Empty NPC array returned.");
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to parse NPC JSON: " + ex.Message);
            }
        }

        public static Story ParseStory(string json)
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                return JsonSerializer.Deserialize<Story>(json, options)
                       ?? throw new Exception("Empty story object returned.");
            }
            catch (Exception ex)
            {
                throw new Exception("Failed to parse story JSON: " + ex.Message);
            }
        }

    }
}
