using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;

namespace StoryManagerForSkyrim
{
    public static class Database
    {
        //http://172.18.122.214:8081
        private static readonly string ConnectionString = "Host=localhost;Port=5432;Username=dwemer;Password=dwemer;Database=dwemer;";

        //public static int LastSpeechRowId = 0;

        public static NpgsqlConnection GetConnection()
        {
            var conn = new NpgsqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        public static void TestConnection()
        {
            try
            {
                using var conn = GetConnection();
                using var cmd = new NpgsqlCommand("SELECT 1", conn);
                var result = cmd.ExecuteScalar();
                Console.WriteLine("Database connection OK: " + result);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Database connection failed: " + ex.Message);
            }
        }

        public static void InsertNpc(NPC npc)
        {
            const string sql = @"
        INSERT INTO npc_templates_custom (
            npc_name,
            npc_pers,
            npc_misc,
            melotts_voiceid,
            xtts_voiceid,
            xvasynth_voiceid,
            npc_dynamic
        ) VALUES (
            @name,
            @pers,
            @misc,
            @melotts,
            @xtts,
            @xvasynth,
            @dynamic
        );";

            try
            {
                using var conn = GetConnection();
                using var cmd = new NpgsqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@name", npc.npc_name.ToLower());
                cmd.Parameters.AddWithValue("@pers", npc.npc_pers);
                cmd.Parameters.AddWithValue("@misc", npc.npc_misc ?? "");
                cmd.Parameters.AddWithValue("@melotts", npc.melotts_voiceid ?? "");
                cmd.Parameters.AddWithValue("@xtts", npc.xtts_voiceid ?? "");
                cmd.Parameters.AddWithValue("@xvasynth", npc.xvasynth_voiceid ?? "");
                cmd.Parameters.AddWithValue("@dynamic", npc.npc_dynamic ?? "");

                cmd.ExecuteNonQuery();
                Console.WriteLine($"Inserted NPC: {npc.npc_name}");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error inserting NPC: " + ex.Message);
            }
        }

        public static List<Speech> GetLatestSpeechByNpcNames(List<string> npcNames)
        {
            var results = new List<Speech>();

            if (npcNames == null || npcNames.Count == 0)
                return results;

            try
            {
                using var conn = GetConnection();

                // Add 'praraa' to the filter list
                var allSpeakers = npcNames
                    .Select(n => n.ToLower())
                    .Concat(new[] { "praraa" })
                    .Distinct()
                    .ToList();

                // Create SQL placeholders
                List<string> parameterPlaceholders = new List<string>();
                for (int i = 0; i < allSpeakers.Count; i++)
                {
                    parameterPlaceholders.Add($"@name{i}");
                }

                string sqlQuery = $@"
                    SELECT sess, speaker, speech, rowid
                    FROM public.speech
                    WHERE LOWER(speaker) IN ({string.Join(", ", parameterPlaceholders)})
                    ORDER BY rowid DESC
                    LIMIT 20;";

                using var cmd = new NpgsqlCommand(sqlQuery, conn);

                for (int i = 0; i < allSpeakers.Count; i++)
                {
                    cmd.Parameters.AddWithValue($"@name{i}", allSpeakers[i]);
                }

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    var speechEntry = new Speech
                    {
                        sess = reader["sess"] as string,
                        speaker = reader["speaker"] as string,
                        speech = reader["speech"] as string,
                        rowid = reader["rowid"] is DBNull ? 0 : Convert.ToInt32(reader["rowid"])
                    };

                    results.Add(speechEntry);
                }

                results.Reverse(); // chronological order
            }
            catch (Exception ex)
            {
                Console.WriteLine("[Database] Error querying latest speech: " + ex.Message);
            }

            return results;
        }


        public static void UpdateNpcPers(string npcName, string updatedPers)
        {
            const string sql = @"
                                UPDATE npc_templates_custom
                                SET npc_pers = @pers
                                WHERE npc_name = @name;";

            try
            {
                using var conn = GetConnection();
                using var cmd = new NpgsqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@name", npcName.ToLower());
                cmd.Parameters.AddWithValue("@pers", updatedPers);

                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    Console.WriteLine($"Updated npc_pers for {npcName}:\n{updatedPers}\n");
                }
                else
                {
                    Console.WriteLine($"No matching NPC found for name: {npcName}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error updating npc_pers: " + ex.Message);
            }
        }
    }
}
