using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StoryManagerForSkyrim;

namespace StoryManager.Models
{
    public class Story
    {
        public string StoryTitle { get; set; }
        public string StoryIntro { get; set; }

        public string StorySummary { get; set; }

        public List<NPC> Characters { get; set; }
    }
}
