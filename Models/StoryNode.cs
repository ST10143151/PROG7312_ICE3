namespace GameScriptManager.Web.Models;

public class StoryNode
{
    public int Number { get; set; }
    public string Text { get; set; }
    public StoryNode? Next { get; set; }

    public StoryNode(int number, string text)
    {
        Number = number;
        Text = text;
        Next = null;
    }

    public override string ToString() => $"{Number}: {Text}";
}
