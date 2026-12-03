using System;
using System.Collections.Generic;
using System.Drawing;

namespace UNO_ProgrammedInterphase
{
    // =========================================================================
    // ENUMS & CORE DOMAIN MODELS (Official UNO Rules - unorules.org)
    // =========================================================================

    public enum UnoColor
    {
        Red = 0,
        Blue = 1,
        Yellow = 2,
        Green = 3,
        Wild = 4
    }

    public enum GameMode
    {
        SinglePlayerVsAI,
        PassAndPlay
    }

    public enum AiDifficulty
    {
        Casual,
        Smart,
        Strategic
    }

    public enum TableTheme
    {
        ClassicEmerald,
        MidnightNavy,
        RoyalCrimson
    }

    public enum HandSortMode
    {
        ByColor,
        ByValue
    }

    /// <summary>
    /// Represents an individual UNO card with official color, value, matching rules,
    /// point scoring, and sorting comparison.
    /// </summary>
    public class UnoCard : IComparable<UnoCard>
    {
        public UnoColor Color { get; set; }
        public string Value { get; set; } // "0"-"9", "Skip", "Reverse", "+2", "Wild", "Wild +4"

        public UnoCard(UnoColor color, string value)
        {
            Color = color;
            Value = value;
        }

        public bool IsWild
        {
            get { return Color == UnoColor.Wild || Value == "Wild" || Value == "Wild +4"; }
        }

        public bool IsAction
        {
            get { return Value == "Skip" || Value == "Reverse" || Value == "+2"; }
        }

        public bool IsNumberCard
        {
            get
            {
                int parsed;
                return Color != UnoColor.Wild && int.TryParse(Value, out parsed);
            }
        }

        public Color DisplayColor
        {
            get { return GetDisplayColor(Color); }
        }

        public static Color GetDisplayColor(UnoColor color)
        {
            switch (color)
            {
                case UnoColor.Red:
                    return System.Drawing.Color.FromArgb(215, 45, 45);
                case UnoColor.Blue:
                    return System.Drawing.Color.FromArgb(35, 95, 195);
                case UnoColor.Yellow:
                    return System.Drawing.Color.FromArgb(238, 190, 28);
                case UnoColor.Green:
                    return System.Drawing.Color.FromArgb(38, 150, 82);
                default:
                    return System.Drawing.Color.FromArgb(32, 34, 40);
            }
        }

        public Color TextColor
        {
            get
            {
                return (Color == UnoColor.Yellow)
                    ? System.Drawing.Color.FromArgb(30, 30, 30)
                    : System.Drawing.Color.White;
            }
        }

        /// <summary>
        /// Official UNO Scoring:
        /// - Number cards (0-9) = Face Value
        /// - Skip, Reverse, Draw Two (+2) = 20 Points
        /// - Wild and Wild Draw Four (+4) = 50 Points
        /// </summary>
        public int PointValue
        {
            get
            {
                if (IsWild) return 50;
                if (IsAction) return 20;
                int num;
                if (int.TryParse(Value, out num)) return num;
                return 0;
            }
        }

        /// <summary>
        /// Short corner text displayed on custom-painted UNO cards.
        /// </summary>
        public string ShortLabel
        {
            get
            {
                if (Value == "Skip") return "Ø";
                if (Value == "Reverse") return "⇄";
                if (Value == "Wild") return "W";
                if (Value == "Wild +4") return "+4";
                return Value;
            }
        }

        /// <summary>
        /// Official Matching Rule:
        /// Card is playable if it matches the active color, matches the top card's number/symbol,
        /// or is a Wild card. Supports optional House Rule stacking when pendingDrawCount > 0.
        /// </summary>
        public bool CanPlayOn(UnoCard topDiscard, UnoColor activeColor, int pendingDrawCount = 0, bool allowStacking = false)
        {
            if (topDiscard == null) return true;

            if (pendingDrawCount > 0)
            {
                if (!allowStacking) return false;
                if (topDiscard.Value == "+2")
                {
                    return Value == "+2" || Value == "Wild +4";
                }
                if (topDiscard.Value == "Wild +4")
                {
                    return Value == "Wild +4";
                }
                return false;
            }

            if (IsWild) return true;

            if (topDiscard.IsWild)
            {
                return Color == activeColor;
            }

            return (Color == activeColor) || (Value == topDiscard.Value);
        }

        public int CompareTo(UnoCard other)
        {
            if (other == null) return 1;
            int colorCmp = ((int)Color).CompareTo((int)other.Color);
            if (colorCmp != 0) return colorCmp;
            return GetSortOrderValue().CompareTo(other.GetSortOrderValue());
        }

        public int GetSortOrderValue()
        {
            int num;
            if (int.TryParse(Value, out num)) return num;
            if (Value == "Skip") return 10;
            if (Value == "Reverse") return 11;
            if (Value == "+2") return 12;
            if (Value == "Wild") return 13;
            if (Value == "Wild +4") return 14;
            return 99;
        }

        public string Serialize()
        {
            return ((int)Color).ToString() + ":" + Value;
        }

        public static UnoCard Deserialize(string token)
        {
            if (string.IsNullOrWhiteSpace(token)) return null;
            int sep = token.IndexOf(':');
            if (sep <= 0) return null;
            int colorInt;
            if (!int.TryParse(token.Substring(0, sep), out colorInt)) return null;
            string val = token.Substring(sep + 1);
            return new UnoCard((UnoColor)colorInt, val);
        }

        public override string ToString()
        {
            return IsWild ? Value : string.Format("{0} {1}", Color, Value);
        }
    }

    /// <summary>
    /// Wrapper representing a candidate UNO play with a computed heuristic priority score.
    /// Used inside MaxHeap&lt;ScoredCardMove&gt; for AI decision-making and player hints.
    /// </summary>
    public class ScoredCardMove : IComparable<ScoredCardMove>
    {
        public UnoCard Card { get; private set; }
        public int PriorityScore { get; private set; }
        public string Reason { get; private set; }

        public ScoredCardMove(UnoCard card, int priorityScore, string reason)
        {
            Card = card;
            PriorityScore = priorityScore;
            Reason = reason;
        }

        public int CompareTo(ScoredCardMove other)
        {
            if (other == null) return 1;
            return PriorityScore.CompareTo(other.PriorityScore);
        }
    }

    /// <summary>
    /// Abstract base class for UNO players demonstrating OOP inheritance and polymorphism.
    /// </summary>
    public abstract class UnoPlayer
    {
        public string Name { get; set; }
        public List<UnoCard> Hand { get; set; }
        public bool UnoCalled { get; set; }
        public bool VulnerableToUnoCatch { get; set; }
        public int TotalScore { get; set; }
        public int RoundsWon { get; set; }

        public abstract bool IsHuman { get; }
        public virtual string RoleBadge { get { return "Player"; } }

        protected UnoPlayer(string name)
        {
            Name = name;
            Hand = new List<UnoCard>();
            UnoCalled = false;
            VulnerableToUnoCatch = false;
            TotalScore = 0;
            RoundsWon = 0;
        }

        public int CardCount
        {
            get { return Hand.Count; }
        }

        public bool HasColorInHand(UnoColor color)
        {
            for (int i = 0; i < Hand.Count; i++)
            {
                if (!Hand[i].IsWild && Hand[i].Color == color)
                {
                    return true;
                }
            }
            return false;
        }

        public int CalculateHandPoints()
        {
            int sum = 0;
            for (int i = 0; i < Hand.Count; i++)
            {
                sum += Hand[i].PointValue;
            }
            return sum;
        }

        public void SortHand(HandSortMode mode)
        {
            if (mode == HandSortMode.ByColor)
            {
                Hand.Sort();
            }
            else
            {
                Hand.Sort((a, b) =>
                {
                    int valCmp = a.GetSortOrderValue().CompareTo(b.GetSortOrderValue());
                    if (valCmp != 0) return valCmp;
                    return ((int)a.Color).CompareTo((int)b.Color);
                });
            }
        }

        /// <summary>
        /// Counts non-wild cards by color using a Dictionary data structure.
        /// </summary>
        public Dictionary<UnoColor, int> GetColorDistribution()
        {
            Dictionary<UnoColor, int> counts = new Dictionary<UnoColor, int>
            {
                { UnoColor.Red, 0 },
                { UnoColor.Blue, 0 },
                { UnoColor.Yellow, 0 },
                { UnoColor.Green, 0 }
            };

            for (int i = 0; i < Hand.Count; i++)
            {
                if (!Hand[i].IsWild && counts.ContainsKey(Hand[i].Color))
                {
                    counts[Hand[i].Color]++;
                }
            }
            return counts;
        }

        /// <summary>
        /// Evaluates all playable cards using a custom MaxHeap priority queue to find
        /// the highest-priority move. Shared by both AI players and the player Hint feature.
        /// </summary>
        public ScoredCardMove EvaluateBestMove(
            UnoCard topDiscard,
            UnoColor activeColor,
            int nextPlayerCardCount,
            int pendingDrawCount,
            bool allowStacking,
            AiDifficulty strategyLevel)
        {
            MaxHeap<ScoredCardMove> moveHeap = new MaxHeap<ScoredCardMove>();
            Dictionary<UnoColor, int> colorCounts = GetColorDistribution();
            bool hasMatchingColor = HasColorInHand(activeColor);

            for (int i = 0; i < Hand.Count; i++)
            {
                UnoCard card = Hand[i];
                if (!card.CanPlayOn(topDiscard, activeColor, pendingDrawCount, allowStacking))
                {
                    continue;
                }

                int score = 10;
                string reason = "Matches table";

                if (strategyLevel == AiDifficulty.Casual)
                {
                    // Mild preference to save wild cards
                    score = card.IsWild ? 5 : 20 + card.PointValue;
                    reason = card.IsWild ? "Wild fallback" : "Playable match";
                }
                else
                {
                    // Prioritize shedding high-point non-wild cards first
                    score += card.PointValue;

                    // Favor colors we hold many of so we stay in control
                    if (!card.IsWild && colorCounts.ContainsKey(card.Color))
                    {
                        score += colorCounts[card.Color] * 6;
                    }

                    // Strategic offensive play when the next player is close to winning
                    if (nextPlayerCardCount <= 2)
                    {
                        if (card.Value == "+2")
                        {
                            score += 45;
                            reason = "Stop next player (+2)";
                        }
                        else if (card.Value == "Skip" || card.Value == "Reverse")
                        {
                            score += 35;
                            reason = "Block next player";
                        }
                        else if (card.Value == "Wild +4")
                        {
                            // Legal Wild +4 is devastating when opponent is low on cards
                            score += hasMatchingColor ? 5 : 55;
                            reason = hasMatchingColor ? "Bluff Wild +4" : "Legal Wild +4 attack";
                        }
                    }
                    else
                    {
                        // Save wild cards when other strong plays exist
                        if (card.Value == "Wild")
                        {
                            score -= 22;
                            reason = "Save Wild if possible";
                        }
                        else if (card.Value == "Wild +4")
                        {
                            // Strongly avoid illegal Wild +4 unless strategic bluff or no choice
                            score -= hasMatchingColor ? 48 : 15;
                            reason = hasMatchingColor ? "Risky Wild +4 bluff" : "Legal Wild +4";
                        }
                        else if (card.IsAction)
                        {
                            score += 12;
                            reason = "High-value action card";
                        }
                        else
                        {
                            reason = string.Format("Strong {0} card ({1} pts)", card.Color, card.PointValue);
                        }
                    }

                    // Extra strategic bonus for matching color switch when we have a dominant color
                    if (strategyLevel == AiDifficulty.Strategic && !card.IsWild && card.Color != activeColor)
                    {
                        int newColorQty = colorCounts.ContainsKey(card.Color) ? colorCounts[card.Color] : 0;
                        int oldColorQty = colorCounts.ContainsKey(activeColor) ? colorCounts[activeColor] : 0;
                        if (newColorQty > oldColorQty)
                        {
                            score += 14;
                            reason = string.Format("Switch to dominant {0}", card.Color);
                        }
                    }
                }

                moveHeap.Insert(new ScoredCardMove(card, score, reason));
            }

            if (moveHeap.Count == 0) return null;
            return moveHeap.ExtractMax();
        }
    }

    /// <summary>
    /// Human-controlled player.
    /// </summary>
    public class HumanPlayer : UnoPlayer
    {
        public override bool IsHuman { get { return true; } }
        public override string RoleBadge { get { return "Human"; } }

        public HumanPlayer(string name) : base(name)
        {
        }
    }

    /// <summary>
    /// AI-controlled computer opponent with difficulty levels, color frequency analysis,
    /// Wild +4 challenge judgment, and realistic occasional UNO forgetfulness.
    /// </summary>
    public class AiPlayer : UnoPlayer
    {
        private static readonly Random sharedRng = new Random();
        public AiDifficulty Difficulty { get; set; }

        public override bool IsHuman { get { return false; } }
        public override string RoleBadge { get { return "AI - " + Difficulty.ToString(); } }

        public AiPlayer(string name, AiDifficulty difficulty) : base(name)
        {
            Difficulty = difficulty;
        }

        public ScoredCardMove ChooseCard(
            UnoCard topDiscard,
            UnoColor activeColor,
            int nextPlayerCardCount,
            int pendingDrawCount,
            bool allowStacking)
        {
            return EvaluateBestMove(topDiscard, activeColor, nextPlayerCardCount, pendingDrawCount, allowStacking, Difficulty);
        }

        public UnoColor ChooseWildColor()
        {
            Dictionary<UnoColor, int> counts = GetColorDistribution();
            UnoColor bestColor = UnoColor.Red;
            int bestCount = -1;

            UnoColor[] colors = new UnoColor[] { UnoColor.Red, UnoColor.Blue, UnoColor.Yellow, UnoColor.Green };
            for (int i = 0; i < colors.Length; i++)
            {
                UnoColor c = colors[i];
                int count = counts[c];
                if (count > bestCount || (count == bestCount && sharedRng.Next(2) == 0))
                {
                    bestCount = count;
                    bestColor = c;
                }
            }

            return bestColor;
        }

        /// <summary>
        /// Determines whether AI remembers to shout UNO before playing its second-to-last card.
        /// Gives the human player exciting opportunities to click "CATCH UNO!".
        /// </summary>
        public bool ShouldRememberUno()
        {
            int rememberPercent = 75;
            if (Difficulty == AiDifficulty.Casual) rememberPercent = 55;
            else if (Difficulty == AiDifficulty.Strategic) rememberPercent = 88;
            return sharedRng.Next(100) < rememberPercent;
        }

        /// <summary>
        /// Decides whether AI challenges a Wild Draw Four played against it.
        /// </summary>
        public bool ShouldChallengeWildDraw4(int offenderCardCount)
        {
            // More likely to suspect a bluff if offender still holds many cards
            int baseChance = offenderCardCount >= 5 ? 45 : 22;
            if (Difficulty == AiDifficulty.Casual) baseChance = 20;
            if (Difficulty == AiDifficulty.Strategic) baseChance = offenderCardCount >= 4 ? 52 : 25;
            return sharedRng.Next(100) < baseChance;
        }
    }

    /// <summary>
    /// Immutable record of a single turn/event for the live Move Log and analytics.
    /// </summary>
    public class GameMove
    {
        public int TurnNumber { get; private set; }
        public string PlayerName { get; private set; }
        public string Description { get; private set; }
        public UnoColor? ColorPlayed { get; private set; }
        public DateTime Timestamp { get; private set; }

        public GameMove(int turnNumber, string playerName, string description, UnoColor? colorPlayed = null)
        {
            TurnNumber = turnNumber;
            PlayerName = playerName;
            Description = description;
            ColorPlayed = colorPlayed;
            Timestamp = DateTime.Now;
        }

        public override string ToString()
        {
            return string.Format("#{0:D2} [{1}] {2}", TurnNumber, PlayerName, Description);
        }
    }

    /// <summary>
    /// Configurable match settings edited via NewGameSetupForm and Rules menu.
    /// </summary>
    public class GameSettings
    {
        public string HumanPlayerName { get; set; }
        public GameMode Mode { get; set; }
        public int PlayerCount { get; set; } // 2, 3, or 4
        public AiDifficulty Difficulty { get; set; }
        public int TargetScore { get; set; } // 500 (Official), 200 (Quick), or 1 (Single Round)
        public bool EnableWild4Challenge { get; set; }
        public bool AllowDrawStacking { get; set; }
        public bool EnableSoundEffects { get; set; }
        public int AiDelayMs { get; set; }
        public TableTheme Theme { get; set; }

        public GameSettings()
        {
            HumanPlayerName = "You";
            Mode = GameMode.SinglePlayerVsAI;
            PlayerCount = 4;
            Difficulty = AiDifficulty.Smart;
            TargetScore = 500;
            EnableWild4Challenge = true;
            AllowDrawStacking = false;
            EnableSoundEffects = true;
            AiDelayMs = 850;
            Theme = TableTheme.ClassicEmerald;
        }
    }

    /// <summary>
    /// Lifetime player and match statistics persisted to UnoGameStats.txt.
    /// </summary>
    public class UnoGameStats
    {
        public int GamesPlayed { get; set; }
        public int RoundsPlayed { get; set; }
        public int PlayerWins { get; set; }
        public int OpponentWins { get; set; }
        public int CardsPlayedTotal { get; set; }
        public int HighestScore { get; set; }
        public int UnosCaught { get; set; }
        public int ChallengesWon { get; set; }
        public int ChallengesLost { get; set; }
        public string LastSaved { get; set; }

        public UnoGameStats()
        {
            LastSaved = DateTime.Now.ToString();
        }
    }

    /// <summary>
    /// Represents a completed match entry stored in LeaderboardBST and UnoLeaderboard.csv.
    /// </summary>
    public class LeaderboardEntry
    {
        public string WinnerName { get; set; }
        public int Score { get; set; }
        public int RoundsPlayed { get; set; }
        public string ModeLabel { get; set; }
        public DateTime DateAchieved { get; set; }

        public LeaderboardEntry(string winnerName, int score, int roundsPlayed, string modeLabel, DateTime dateAchieved)
        {
            WinnerName = winnerName;
            Score = score;
            RoundsPlayed = roundsPlayed;
            ModeLabel = modeLabel;
            DateAchieved = dateAchieved;
        }
    }
}
