using System;
using System.Collections.Generic;

namespace UNO_ProgrammedInterphase
{
    // =========================================================================
    // CUSTOM & STANDARD DATA STRUCTURES FOR UNO
    // Demonstrates:
    //  1. MaxHeap<T> (Custom Binary Max-Heap / Priority Queue backed by array/list)
    //     -> Used by AI opponents & Player Hint system to rank playable cards.
    //  2. LeaderboardBST (Custom Binary Search Tree)
    //     -> Stores and retrieves match high scores in descending rank order.
    //  3. Stack<UnoCard> (LIFO Stacks)
    //     -> Used for both the Draw Deck and Discard Pile.
    //  4. Queue<GameMove> & Stack<GameMove>
    //     -> Used for bounded live move log and recent-turn inspection.
    //  5. Dictionary<UnoColor, int>
    //     -> Tracks card color analytics and AI color frequency distribution.
    //  6. Arrays + Fisher-Yates Shuffling
    //     -> Standard 108-card deck generation and unbiased shuffling.
    // =========================================================================

    /// <summary>
    /// Custom Binary Max-Heap (Priority Queue) implementing O(log n) Insert and ExtractMax.
    /// </summary>
    public class MaxHeap<T> where T : IComparable<T>
    {
        private readonly List<T> items = new List<T>();

        public int Count
        {
            get { return items.Count; }
        }

        public void Insert(T item)
        {
            items.Add(item);
            HeapifyUp(items.Count - 1);
        }

        public T Peek()
        {
            if (items.Count == 0) throw new InvalidOperationException("Heap is empty.");
            return items[0];
        }

        public T ExtractMax()
        {
            if (items.Count == 0) throw new InvalidOperationException("Heap is empty.");

            T max = items[0];
            int lastIndex = items.Count - 1;
            items[0] = items[lastIndex];
            items.RemoveAt(lastIndex);

            if (items.Count > 0)
            {
                HeapifyDown(0);
            }
            return max;
        }

        private void HeapifyUp(int index)
        {
            while (index > 0)
            {
                int parent = (index - 1) / 2;
                if (items[index].CompareTo(items[parent]) > 0)
                {
                    Swap(index, parent);
                    index = parent;
                }
                else
                {
                    break;
                }
            }
        }

        private void HeapifyDown(int index)
        {
            int count = items.Count;
            while (true)
            {
                int left = (2 * index) + 1;
                int right = (2 * index) + 2;
                int largest = index;

                if (left < count && items[left].CompareTo(items[largest]) > 0)
                {
                    largest = left;
                }
                if (right < count && items[right].CompareTo(items[largest]) > 0)
                {
                    largest = right;
                }

                if (largest != index)
                {
                    Swap(index, largest);
                    index = largest;
                }
                else
                {
                    break;
                }
            }
        }

        private void Swap(int i, int j)
        {
            T temp = items[i];
            items[i] = items[j];
            items[j] = temp;
        }
    }

    /// <summary>
    /// Custom Binary Search Tree (BST) storing LeaderboardEntry objects ordered by Score.
    /// Uses reverse in-order traversal (Right -> Node -> Left) to return rankings highest-first.
    /// </summary>
    public class LeaderboardBST
    {
        private class BSTNode
        {
            public LeaderboardEntry Entry;
            public BSTNode Left;
            public BSTNode Right;

            public BSTNode(LeaderboardEntry entry)
            {
                Entry = entry;
            }
        }

        private BSTNode root;
        public int Count { get; private set; }

        public void Clear()
        {
            root = null;
            Count = 0;
        }

        public void Insert(LeaderboardEntry entry)
        {
            if (entry == null) return;
            root = InsertRecursive(root, entry);
            Count++;
        }

        private BSTNode InsertRecursive(BSTNode node, LeaderboardEntry entry)
        {
            if (node == null)
            {
                return new BSTNode(entry);
            }

            // Higher scores go right; tie-break by more recent date on the right
            if (entry.Score < node.Entry.Score)
            {
                node.Left = InsertRecursive(node.Left, entry);
            }
            else if (entry.Score > node.Entry.Score)
            {
                node.Right = InsertRecursive(node.Right, entry);
            }
            else
            {
                if (entry.DateAchieved >= node.Entry.DateAchieved)
                {
                    node.Right = InsertRecursive(node.Right, entry);
                }
                else
                {
                    node.Left = InsertRecursive(node.Left, entry);
                }
            }

            return node;
        }

        /// <summary>
        /// Reverse in-order traversal returning up to maxResults entries sorted descending by score.
        /// </summary>
        public List<LeaderboardEntry> GetTopDescending(int maxResults = 50)
        {
            List<LeaderboardEntry> result = new List<LeaderboardEntry>();
            TraverseDescending(root, result, maxResults);
            return result;
        }

        private void TraverseDescending(BSTNode node, List<LeaderboardEntry> result, int maxResults)
        {
            if (node == null || result.Count >= maxResults) return;

            TraverseDescending(node.Right, result, maxResults);
            if (result.Count < maxResults)
            {
                result.Add(node.Entry);
            }
            TraverseDescending(node.Left, result, maxResults);
        }

        /// <summary>
        /// Searches the tree for all recorded wins matching a player name filter.
        /// </summary>
        public List<LeaderboardEntry> SearchByPlayer(string query)
        {
            List<LeaderboardEntry> all = GetTopDescending(int.MaxValue);
            if (string.IsNullOrWhiteSpace(query)) return all;

            List<LeaderboardEntry> matches = new List<LeaderboardEntry>();
            string lowered = query.Trim().ToLowerInvariant();
            for (int i = 0; i < all.Count; i++)
            {
                if (all[i].WinnerName != null && all[i].WinnerName.ToLowerInvariant().Contains(lowered))
                {
                    matches.Add(all[i]);
                }
            }
            return matches;
        }
    }

    /// <summary>
    /// Official 108-card Classic UNO Deck backed by a LIFO Stack&lt;UnoCard&gt;
    /// with Fisher-Yates array shuffling and safe discard recycling.
    /// </summary>
    public class UnoDeck
    {
        private readonly Stack<UnoCard> drawStack = new Stack<UnoCard>();
        private readonly Random rng = new Random();

        public UnoDeck()
        {
            Reset();
        }

        public int RemainingCount
        {
            get { return drawStack.Count; }
        }

        public void Reset()
        {
            List<UnoCard> buffer = new List<UnoCard>(108);
            UnoColor[] colors = new UnoColor[]
            {
                UnoColor.Red,
                UnoColor.Blue,
                UnoColor.Yellow,
                UnoColor.Green
            };

            for (int c = 0; c < colors.Length; c++)
            {
                UnoColor color = colors[c];
                // One '0' per color
                buffer.Add(new UnoCard(color, "0"));

                // Two of each '1'-'9' per color
                for (int num = 1; num <= 9; num++)
                {
                    buffer.Add(new UnoCard(color, num.ToString()));
                    buffer.Add(new UnoCard(color, num.ToString()));
                }

                // Two of each action card per color
                string[] actions = new string[] { "Skip", "Reverse", "+2" };
                for (int a = 0; a < actions.Length; a++)
                {
                    buffer.Add(new UnoCard(color, actions[a]));
                    buffer.Add(new UnoCard(color, actions[a]));
                }
            }

            // 4 Wild + 4 Wild Draw Four cards (Total = 108 classic UNO cards)
            for (int w = 0; w < 4; w++)
            {
                buffer.Add(new UnoCard(UnoColor.Wild, "Wild"));
                buffer.Add(new UnoCard(UnoColor.Wild, "Wild +4"));
            }

            LoadShuffled(buffer);
        }

        public void LoadShuffled(List<UnoCard> sourceCards)
        {
            UnoCard[] arr = sourceCards.ToArray();
            // Fisher-Yates shuffle on array
            for (int i = arr.Length - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                UnoCard temp = arr[i];
                arr[i] = arr[j];
                arr[j] = temp;
            }

            drawStack.Clear();
            for (int i = 0; i < arr.Length; i++)
            {
                drawStack.Push(arr[i]);
            }
        }

        public void LoadExactOrder(List<UnoCard> topToBottom)
        {
            drawStack.Clear();
            for (int i = topToBottom.Count - 1; i >= 0; i--)
            {
                drawStack.Push(topToBottom[i]);
            }
        }

        public List<UnoCard> ExportTopToBottom()
        {
            return new List<UnoCard>(drawStack.ToArray());
        }

        /// <summary>
        /// Returns a card (such as an initial Wild +4) back into the deck and reshuffles.
        /// </summary>
        public void ReturnAndShuffle(UnoCard card)
        {
            if (card == null) return;
            List<UnoCard> all = ExportTopToBottom();
            all.Add(card);
            LoadShuffled(all);
        }

        /// <summary>
        /// Safely recycles all discard pile cards beneath the top card into the draw stack.
        /// Never creates duplicate cards when players hold almost the whole deck.
        /// </summary>
        public bool ReshuffleFromDiscard(Stack<UnoCard> discardStack)
        {
            if (discardStack == null || discardStack.Count <= 1)
            {
                return false;
            }

            UnoCard topCard = discardStack.Pop();
            List<UnoCard> recycled = new List<UnoCard>();
            while (discardStack.Count > 0)
            {
                recycled.Add(discardStack.Pop());
            }
            discardStack.Push(topCard);

            LoadShuffled(recycled);
            return drawStack.Count > 0;
        }

        public UnoCard Draw(Stack<UnoCard> discardStack)
        {
            if (drawStack.Count == 0)
            {
                ReshuffleFromDiscard(discardStack);
            }

            if (drawStack.Count == 0)
            {
                return null; // Extremely rare edge case: all 108 cards in players' hands
            }

            return drawStack.Pop();
        }
    }

    /// <summary>
    /// Tracks turn-by-turn move history using both a bounded Queue&lt;GameMove&gt; (FIFO display log)
    /// and a Stack&lt;GameMove&gt; (LIFO recent move lookup), plus a Dictionary&lt;UnoColor, int&gt;
    /// for match color statistics.
    /// </summary>
    public class MoveHistoryLog
    {
        private readonly Queue<GameMove> rollingQueue = new Queue<GameMove>();
        private readonly Stack<GameMove> moveStack = new Stack<GameMove>();
        private readonly Dictionary<UnoColor, int> colorFrequency = new Dictionary<UnoColor, int>();
        private readonly int maxEntries;
        private int turnCounter = 0;

        public MoveHistoryLog(int maxEntries = 80)
        {
            this.maxEntries = maxEntries;
            Reset();
        }

        public void Reset()
        {
            rollingQueue.Clear();
            moveStack.Clear();
            colorFrequency.Clear();
            colorFrequency[UnoColor.Red] = 0;
            colorFrequency[UnoColor.Blue] = 0;
            colorFrequency[UnoColor.Yellow] = 0;
            colorFrequency[UnoColor.Green] = 0;
            colorFrequency[UnoColor.Wild] = 0;
            turnCounter = 0;
        }

        public GameMove AddEntry(string playerName, string description, UnoColor? colorPlayed = null)
        {
            turnCounter++;
            GameMove move = new GameMove(turnCounter, playerName, description, colorPlayed);
            rollingQueue.Enqueue(move);
            moveStack.Push(move);

            if (rollingQueue.Count > maxEntries)
            {
                rollingQueue.Dequeue();
            }

            if (colorPlayed.HasValue && colorFrequency.ContainsKey(colorPlayed.Value))
            {
                colorFrequency[colorPlayed.Value]++;
            }

            return move;
        }

        public GameMove PeekLastMove()
        {
            return moveStack.Count > 0 ? moveStack.Peek() : null;
        }

        public List<GameMove> GetEntriesNewestFirst()
        {
            List<GameMove> list = new List<GameMove>(rollingQueue.ToArray());
            list.Reverse();
            return list;
        }

        public Dictionary<UnoColor, int> GetColorAnalytics()
        {
            return new Dictionary<UnoColor, int>(colorFrequency);
        }
    }
}
