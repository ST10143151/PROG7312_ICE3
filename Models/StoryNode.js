namespace GameScriptManager.Web.Models
{
    /// <summary>One paragraph of the story.</summary>
    public sealed class StoryNode
    {
        public int Number { get; }
        public string Text { get; }
        public StoryNode? Next { get; set; }

        public StoryNode(int number, string text)
        {
            Number = number;
            Text = text;
        }
    }
}
