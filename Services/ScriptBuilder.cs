using GameScriptManager.Web.Models;

namespace GameScriptManager.Web.Services
{
    /// <summary>
    /// Assembles the unordered script into a linked list and sorts it.
    /// </summary>
    public sealed class ScriptBuilder
    {
        public GameScriptLinkedList BuildAndSort()
        {
            var list = new GameScriptLinkedList();
            foreach (var item in SampleData.GetUnordered())
            {
                list.AddLast(new StoryNode(item.Number, item.Text));
            }
            list.Sort();
            return list;
        }

        public int ClampIndex(int i, int count)
        {
            if (count <= 0) return 0;
            if (i < 0) return 0;
            if (i >= count) return count - 1;
            return i;
        }
    }
}
