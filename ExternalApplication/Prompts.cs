using System.Text.Json;

namespace StoryManagerForSkyrim
{
    public static class Prompts
    {
        public static string GenerateCharacterJson =>
            @"Generate a Skyrim-compatible character in JSON format.
            Include:
            - name
            - race (any from Skyrim)
            - class or role
            - background
            - personality (traits and goals)
            Output valid compact JSON only. No explanations or code blocks.";

        //public static string GenerateLinkedNpcSet =>
        //    @"Generate 5 Skyrim-compatible NPCs in JSON format. Each must include the following fields:

        //    - npc_name: The character's name, use only names, no surnames. 
        //    - npc_pers: A prompt for roleplaying the character
        //    - npc_misc: Comma-separated tags (e.g., race, faction, tone, region)
        //    - xvasynth_voiceid: Always use 'sk_femalekhajiit', this is a placeholder, the character does not need to be a khajiit
        //    - npc_dynamic: Description of the character's tone, behavior, and subtle references to a shared secret

        //    The three characters must be connected by a hidden shared event, location, or artifact. The secret should only be discoverable by talking to all three characters — it should be suggested through subtle references in their npc_dynamic field.

        //    Output only valid JSON. The JSON must be a flat array of 5 objects. No text or explanation outside of the array.";

        public static string GenerateFullNpcMysteryJson =>
            @"Generate 5 Skyrim-compatible NPCs as a valid JSON array of 5 objects. The story is a fixed, self-contained court mystery. All five NPCs were involved in the event under investigation. The player is a royal investigator sent to uncover the truth through conversation. All NPCs are physically present in the court, fully aware of the investigator's authority, and know it is in their best interest to cooperate.

            Each object must include the following fields:

            - npc_name: A long, unique, single-word name (no symbols, no surnames)
            - npc_pers: A complete roleplaying prompt containing:
                - First line: “This character will share FACTS freely and only reveal SECRETS when presented with specific information from others. If this character is a culprit, they will also have a CONFESSION, which is only revealed when two specific SECRETS have been told to them.”
                - A short statement (1–2 sentences) describing the situation under investigation, from this NPC’s perspective
                - The character’s biography
                - “Actitud”: the character’s initial tone toward the royal investigator
                - One FACT the character will share freely. This must name another NPC directly
                - One SECRET that will be revealed when the triggering FACT (or statement) is presented
                    • The SECRET must include a short, clear explanation of what reveals it (e.g., “Revealed when someone says Ilvan delivered an unsealed scroll”)
                - If the NPC is a culprit, they must also have a CONFESSION:
                    • CONFESSION is a final hidden statement that reveals their guilt
                    • It is revealed only when two specific SECRETS from other NPCs are known
                    • Include exactly which SECRETS unlock it (as descriptive text)

            - npc_misc: Comma-separated list of tags (e.g., race, faction, tone, region)
            - xvasynth_voiceid: Always use 'sk_femalekhajiit'
            - npc_dynamic: A short sentence describing the NPC’s tone, behavior, and subtle references to the shared secret

            - template_name: This must be one of the following fixed values, used only to determine the NPC’s visual appearance in-game:  
            Advisor, Arcane, Cunning, Envoy, ForbiddenMagic, Leader, OldPower, Revolutionary, Ruler, NobleWarrior  
            The `template_name` has no effect on personality or behavior — it is used only to select the actor's appearance during spawning.  
            Each template must be used no more than once per set of NPCs. Choose the most visually appropriate template based on the NPC’s role or tone.

            Additional rules:

            - All FACTS must name another NPC directly
            - Every SECRET must be revealed by one specific FACT or statement
            - Every CONFESSION must require two specific SECRETS to be revealed
            - No SECRET may be revealed by something the same NPC said
            - There must be 1 or 2 culprits
            - The mystery must be simple, grounded, and fully resolvable through conversation
            - Output must be strictly valid JSON and include only the array of 5 objects. No summaries or extra text.";

        public static string GenerateStory =>
            @"Generate a complete story for a self-contained Skyrim-compatible court mystery. Output must be a valid JSON object with the following fields:

            - StoryTitle: A short, unique title for the mystery
            - StoryIntro : A short summary of the investigation shown to the player at the beginning of the game
            - StorySummary: A concise, omniscient overview of the entire situation — what truly happened, from a god-like perspective, including the real culprits, their actions, and the truth that the player must uncover through conversation
            - characters: A flat JSON array of 5 NPC objects. All five NPCs are physically present in the court and were involved in the event under investigation. The player is a royal investigator sent to uncover the truth through conversation. Each NPC is aware of the investigator's role and knows it's in their best interest to cooperate.

            Each character object must include the following fields:

            - npc_name: A long, unique name followed by a nickname, use _ instead of spaces (no symbols)
            - npc_pers: A complete roleplaying prompt containing:
                - First line: “This character will share FACTS freely and only reveal SECRETS when presented with specific information from others. If this character is a culprit, they will also have a CONFESSION, which is only revealed when two specific SECRETS have been told to them.”
                - A short statement (1–2 sentences) describing the situation under investigation, from this NPC’s perspective
                - The character’s biography
                - “Actitud”: the character’s initial tone toward the royal investigator
                - One FACT the character will share freely. This must name another NPC directly
                - One SECRET that will be revealed when the triggering FACT (or statement) is presented
                    • The SECRET must include a short, clear explanation of what reveals it (e.g., “Revealed when someone says Ilvan delivered an unsealed scroll”)
                - If the NPC is a culprit, they must also have a CONFESSION:
                    • CONFESSION is a final hidden statement that reveals their guilt
                    • It is revealed only when two specific SECRETS from other NPCs are known
                    • Include exactly which SECRETS unlock it (as descriptive text)

            - npc_misc: Comma-separated list of tags (e.g., race, faction, tone, region)
            - xvasynth_voiceid: Always use 'sk_femalekhajiit'
            - npc_dynamic: A short sentence describing the NPC’s tone, behavior, and subtle references to the shared secret
            - template_name: One of the following fixed values, used only to select the NPC’s visual appearance in-game:
                Advisor, Arcane, Cunning, Envoy, ForbiddenMagic, Leader, OldPower, Revolutionary, Ruler, NobleWarrior
                Each template must appear only once per set. Choose the most visually appropriate template based on the NPC's role or tone.

            Additional rules:

            - All FACTS must name another NPC directly
            - Every SECRET must be revealed by one specific FACT or statement
            - Every CONFESSION must require two specific SECRETS to be revealed
            - No SECRET may be revealed by something the same NPC said
            - There must be 1 or 2 culprits
            - The mystery must be simple, grounded, and fully resolvable through conversation
            - Output must be a valid JSON object containing StoryTitle, StoryIntro, and Characters (array of 5 NPCs). Do not include explanations, summaries, or extra text.";





        public static string GenerateUpdatePromptFromSpeech(List<Speech> speech, List<NPC> characters)
        {
            string characterSection = JsonSerializer.Serialize(characters, new JsonSerializerOptions { WriteIndented = true });
            string conversationLog = string.Join("\n", speech.Select(s => $"{s.speaker}: {s.speech}"));

            return
                "You are a logic processor inside a story-based mystery game.\n" +
                "Your task is to analyze player-triggered conversation and determine which NPCs should reveal new information.\n\n" +
                "The player character is named Praraa, a royal investigator. Anything Praraa says or asks is significant.\n" +
                
                "Your top priority is to keep the plot moving forward. Introduce useful, relevant information—especially details that fill gaps, add context, or advance the mystery or relationships. Only add content that makes logical sense for that character to reveal.\n\n" +
                "NPCs have structured biographies with the following mechanics:\n\n" +
                "- FACTS: Freely shared by the character.\n" +
                "- SECRETS: Only revealed when the character is presented with a specific FACT from another NPC.\n" +
                "- CONFESSIONS: Only revealed when two specific SECRETS from others are known by the character.\n\n" +
                "You may suggest at most one new FACT, SECRET or CONFESSION per character, even if multiple would qualify.\n" +
                "Do not delete or modify any existing content. Only append new content to the correct section.\n\n" +
                "Below is the full list of NPCs and their current bios:\n\n" +
                characterSection + "\n\n" +
                "If the Conversation Log includes 10 or more messages, you must always update at least one NPC.\n\n" +
                "Conversation Log:\n" +
                conversationLog + "\n\n" +
                "Return a JSON array containing only the NPCs whose bios should be updated.\n" +
                "Each object must include:\n" +
                "- npc_name: The character’s name\n" +
                "- npc_pers: The full updated npc_pers string, with the new FACT, SECRET or CONFESSION properly added to the correct section.\n\n" +
                "In rare cases where no new content is reasonable, return an empty array: []. But your default behavior should be to help move the story forward with something new.";
        }

        public static string GenerateNewCharacterPrompt(List<Speech> speech, List<NPC> characters)
        {
            string characterNames = string.Join(", ", characters.Select(c => c.npc_name));
            string conversationLog = string.Join("\n", speech.Select(s => $"{s.speaker}: {s.speech}"));

            return
                "The player is a royal investigator named Praraa, currently uncovering a court mystery through conversation. Occasionally, NPCs will mention other characters who are not yet part of the scene.\n\n" +
                "Your task is to generate a single new Skyrim-compatible NPC as a valid JSON object, if the conversation log below references a character not already in the existing character list.\n\n" +
                "This new NPC must have the following structure:\n\n" +
                "- npc_name: A long, unique, single-word name (no symbols, no surnames)\n" +
                "- npc_pers: A complete roleplaying prompt containing:\n" +
                "    - First line: “This character will share FACTS freely and only reveal SECRETS when presented with specific information from others. If this character is a culprit, they will also have a CONFESSION, which is only revealed when two specific SECRETS have been told to them.”\n" +
                "    - A short 1–2 sentence description of the mystery from the NPC’s perspective\n" +
                "    - The character’s biography\n" +
                "    - Actitud: The NPC’s initial tone toward the investigator\n" +
                "    - One FACT (freely shared), which must name an existing character directly\n" +
                "- npc_misc: Comma-separated list of tags like race, faction, tone, region\n" +
                "- xvasynth_voiceid: Always 'sk_femalekhajiit'\n" +
                "- npc_dynamic: A short sentence describing tone, behavior, and subtle references to the shared secret\n" +
                "- template_name: One of the following fixed values: Advisor, Arcane, Cunning, Envoy, ForbiddenMagic, Leader, OldPower, Revolutionary, Ruler, NobleWarrior. This determines appearance only, and must not repeat templates already used by existing NPCs.\n\n" +
                "Important rules:\n" +
                "- This new NPC must only contain FACTS — no SECRETS or CONFESSIONS\n" +
                "- The FACT must be useful and reference an existing character\n" +
                "- The NPC must be logically coherent, grounded in the existing character list and conversation\n" +
                "- Output must be a strictly valid JSON object, and nothing else. Do not include summaries or explanations.\n\n" +
                "Here is the current list of characters in the scene:\n" +
                characterNames + "\n\n" +
                "Here is the latest conversation log:\n" +
                conversationLog + "\n\n" +
                "Return only the new character as a single JSON object. If no character should be added, return an empty object: {}";
        }
    }

}