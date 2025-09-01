using System.Collections.Generic;
using System.Text;

namespace GameScriptManager.Web.Models
{
    /// <summary>
    /// Singly linked list of StoryNode with in-place Merge Sort by Number.
    /// </summary>
    public sealed class GameScriptLinkedList
    {
        public StoryNode? Head { get; private set; }
        public int Count { get; private set; }

        public GameScriptLinkedList()
        {
            Head = null;
            Count = 0;
        }

        public void AddLast(StoryNode node)
        {
            if (Head is null)
            {
                Head = node;
            }
            else
            {
                var cur = Head;
                while (cur!.Next is not null)
                    cur = cur.Next;
                cur.Next = node;
            }
            Count++;
        }

        public void Sort()
        {
            Head = MergeSort(Head);
        }

        public List<StoryNode> ToList()
        {
            var list = new List<StoryNode>(Count);
            var curr = Head;
            while (curr is not null)
            {
                list.Add(curr);
                curr = curr.Next;
            }
            return list;
        }

        public string ToJoinedString(string separator = "\n\n", bool includeNumbers = true)
        {
            var parts = new List<string>(Count);
            var curr = Head;
            while (curr is not null)
            {
                parts.Add(includeNumbers ? $"{curr.Number}. {curr.Text}" : curr.Text);
                curr = curr.Next;
            }
            return string.Join(separator, parts);
        }

        // Merge sort internals
        private static StoryNode? MergeSort(StoryNode? head)
        {
            if (head is null || head.Next is null) return head;

            var middle = GetMiddle(head);
            var nextToMiddle = middle.Next;
            middle.Next = null;

            var left = MergeSort(head);
            var right = MergeSort(nextToMiddle);

            return SortedMerge(left, right);
        }

        private static StoryNode GetMiddle(StoryNode head)
        {
            var slow = head;
            var fast = head.Next;
            while (fast is not null && fast.Next is not null)
            {
                slow = slow.Next!;
                fast = fast.Next.Next;
            }
            return slow;
        }

        private static StoryNode? SortedMerge(StoryNode? a, StoryNode? b)
        {
            if (a is null) return b;
            if (b is null) return a;

            if (a.Number <= b.Number)
            {
                a.Next = SortedMerge(a.Next, b);
                return a;
            }
            else
            {
                b.Next = SortedMerge(a, b.Next);
                return b;
            }
        }
    }
}
