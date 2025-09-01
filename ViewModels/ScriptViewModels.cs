using System.Collections.Generic;
using GameScriptManager.Web.Models;

namespace GameScriptManager.Web.ViewModels
{
    public sealed class FullScriptViewModel
    {
        public string Combined { get; set; } = string.Empty;
        public List<StoryNode> OrderedNodes { get; set; } = new List<StoryNode>();
    }

    public sealed class LineViewModel
    {
        public int Index { get; set; }
        public int Count { get; set; }
        public StoryNode? Current { get; set; }
    }
}
