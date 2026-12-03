using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace UNO_ProgrammedInterphase
{
    // =========================================================================
    // FILE PERSISTENCE SERVICE
    // Handles:
    //  1. Lifetime Statistics (UnoGameStats.txt)
    //  2. Match Leaderboard & History CSV (UnoLeaderboard.csv -> LeaderboardBST)
    //  3. Full Save & Resume Game State (*.uno files via SaveFileDialog/OpenFileDialog)
    // =========================================================================

    public class SavedGameSnapshot
    {
        public GameSettings Settings { get; set; }
        public int CurrentRound { get; set; }
        public int CurrentPlayerIndex { get; set; }
        public int TurnDirection { get; set; }
        public UnoColor ActiveColor { get; set; }
        public int PendingDrawCount { get; set; }
        public bool HasDrawnThisTurn { get; set; }
        public List<UnoCard> DeckCardsTopToBottom { get; set; }
        public List<UnoCard> DiscardCardsTopToBottom { get; set; }
        public List<SavedPlayerData> Players { get; set; }

        public SavedGameSnapshot()
        {
            Settings = new GameSettings();
            DeckCardsTopToBottom = new List<UnoCard>();
            DiscardCardsTopToBottom = new List<UnoCard>();
            Players = new List<SavedPlayerData>();
        }
    }

    public class SavedPlayerData
    {
        public string Name { get; set; }
        public bool IsHuman { get; set; }
        public AiDifficulty Difficulty { get; set; }
        public int TotalScore { get; set; }
        public int RoundsWon { get; set; }
        public bool UnoCalled { get; set; }
        public bool VulnerableToUnoCatch { get; set; }
        public List<UnoCard> Hand { get; set; }

        public SavedPlayerData()
        {
            Hand = new List<UnoCard>();
        }
    }

    public static class FileStorageService
    {
        private static string cachedDataDirectory;

        public static string DataDirectory
        {
            get
            {
                if (!string.IsNullOrEmpty(cachedDataDirectory)) return cachedDataDirectory;

                string exeDir = Path.GetDirectoryName(typeof(FileStorageService).Assembly.Location);
                if (!string.IsNullOrEmpty(exeDir) && IsDirectoryWritable(exeDir))
                {
                    cachedDataDirectory = exeDir;
                    return cachedDataDirectory;
                }

                string appDataDir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "UNO_ProgrammedInterphase");
                try
                {
                    Directory.CreateDirectory(appDataDir);
                }
                catch
                {
                    appDataDir = Path.GetTempPath();
                }

                cachedDataDirectory = appDataDir;
                return cachedDataDirectory;
            }
        }

        private static bool IsDirectoryWritable(string dir)
        {
            try
            {
                string probe = Path.Combine(dir, ".uno_write_test.tmp");
                File.WriteAllText(probe, "ok");
                File.Delete(probe);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static string DefaultStatsPath
        {
            get { return Path.Combine(DataDirectory, "UnoGameStats.txt"); }
        }

        public static string DefaultLeaderboardPath
        {
            get { return Path.Combine(DataDirectory, "UnoLeaderboard.csv"); }
        }

        // ---------------------------------------------------------------------
        // 1. LIFETIME STATS (UnoGameStats.txt)
        // ---------------------------------------------------------------------

        public static void SaveStats(UnoGameStats stats, string filePath = null)
        {
            string path = string.IsNullOrWhiteSpace(filePath) ? DefaultStatsPath : filePath;
            stats.LastSaved = DateTime.Now.ToString("g", CultureInfo.InvariantCulture);

            using (StreamWriter writer = new StreamWriter(path, false, Encoding.UTF8))
            {
                writer.WriteLine("GamesPlayed=" + stats.GamesPlayed);
                writer.WriteLine("RoundsPlayed=" + stats.RoundsPlayed);
                writer.WriteLine("PlayerWins=" + stats.PlayerWins);
                writer.WriteLine("OpponentWins=" + stats.OpponentWins);
                writer.WriteLine("CardsPlayedTotal=" + stats.CardsPlayedTotal);
                writer.WriteLine("HighestScore=" + stats.HighestScore);
                writer.WriteLine("UnosCaught=" + stats.UnosCaught);
                writer.WriteLine("ChallengesWon=" + stats.ChallengesWon);
                writer.WriteLine("ChallengesLost=" + stats.ChallengesLost);
                writer.WriteLine("LastSaved=" + stats.LastSaved);
            }
        }

        public static UnoGameStats LoadStats(string filePath = null)
        {
            string path = string.IsNullOrWhiteSpace(filePath) ? DefaultStatsPath : filePath;
            UnoGameStats stats = new UnoGameStats();
            if (!File.Exists(path)) return stats;

            string[] lines = File.ReadAllLines(path);
            for (int i = 0; i < lines.Length; i++)
            {
                int eq = lines[i].IndexOf('=');
                if (eq <= 0) continue;

                string key = lines[i].Substring(0, eq).Trim();
                string value = lines[i].Substring(eq + 1).Trim();

                if (key == "LastSaved")
                {
                    stats.LastSaved = value;
                    continue;
                }

                int intVal;
                if (!int.TryParse(value, out intVal)) continue;

                if (key == "GamesPlayed") stats.GamesPlayed = intVal;
                else if (key == "RoundsPlayed") stats.RoundsPlayed = intVal;
                else if (key == "PlayerWins") stats.PlayerWins = intVal;
                else if (key == "OpponentWins") stats.OpponentWins = intVal;
                else if (key == "CardsPlayedTotal") stats.CardsPlayedTotal = intVal;
                else if (key == "HighestScore") stats.HighestScore = intVal;
                else if (key == "UnosCaught") stats.UnosCaught = intVal;
                else if (key == "ChallengesWon") stats.ChallengesWon = intVal;
                else if (key == "ChallengesLost") stats.ChallengesLost = intVal;
            }

            return stats;
        }

        // ---------------------------------------------------------------------
        // 2. LEADERBOARD CSV <-> BINARY SEARCH TREE (LeaderboardBST)
        // ---------------------------------------------------------------------

        public static LeaderboardBST LoadLeaderboardTree(string filePath = null)
        {
            string path = string.IsNullOrWhiteSpace(filePath) ? DefaultLeaderboardPath : filePath;
            LeaderboardBST tree = new LeaderboardBST();
            if (!File.Exists(path)) return tree;

            string[] lines = File.ReadAllLines(path);
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (string.IsNullOrEmpty(line) || line.StartsWith("WinnerName,")) continue;

                string[] parts = line.Split(',');
                if (parts.Length < 5) continue;

                string winner = parts[0].Trim();
                int score;
                int rounds;
                DateTime achieved;

                if (!int.TryParse(parts[1].Trim(), out score)) continue;
                if (!int.TryParse(parts[2].Trim(), out rounds)) rounds = 1;
                string mode = parts[3].Trim();
                if (!DateTime.TryParse(parts[4].Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out achieved))
                {
                    achieved = DateTime.Now;
                }

                tree.Insert(new LeaderboardEntry(winner, score, rounds, mode, achieved));
            }

            return tree;
        }

        public static void AppendLeaderboardEntry(LeaderboardEntry entry, string filePath = null)
        {
            string path = string.IsNullOrWhiteSpace(filePath) ? DefaultLeaderboardPath : filePath;
            bool writeHeader = !File.Exists(path);

            using (StreamWriter writer = new StreamWriter(path, true, Encoding.UTF8))
            {
                if (writeHeader)
                {
                    writer.WriteLine("WinnerName,Score,RoundsPlayed,Mode,DateAchieved");
                }

                string safeName = (entry.WinnerName ?? "Player").Replace(",", " ");
                string safeMode = (entry.ModeLabel ?? "Classic").Replace(",", " ");
                writer.WriteLine(string.Format(
                    CultureInfo.InvariantCulture,
                    "{0},{1},{2},{3},{4}",
                    safeName,
                    entry.Score,
                    entry.RoundsPlayed,
                    safeMode,
                    entry.DateAchieved.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)));
            }
        }

        public static void ExportLeaderboardCsv(LeaderboardBST tree, string destinationPath)
        {
            List<LeaderboardEntry> ranked = tree.GetTopDescending(500);
            using (StreamWriter writer = new StreamWriter(destinationPath, false, Encoding.UTF8))
            {
                writer.WriteLine("Rank,WinnerName,Score,RoundsPlayed,Mode,DateAchieved");
                for (int i = 0; i < ranked.Count; i++)
                {
                    LeaderboardEntry e = ranked[i];
                    writer.WriteLine(string.Format(
                        CultureInfo.InvariantCulture,
                        "{0},{1},{2},{3},{4},{5}",
                        i + 1,
                        (e.WinnerName ?? "Player").Replace(",", " "),
                        e.Score,
                        e.RoundsPlayed,
                        (e.ModeLabel ?? "Classic").Replace(",", " "),
                        e.DateAchieved.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)));
                }
            }
        }

        // ---------------------------------------------------------------------
        // 3. FULL SAVE & RESUME GAME STATE (*.uno)
        // ---------------------------------------------------------------------

        public static void SaveGameSnapshot(SavedGameSnapshot snapshot, string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                writer.WriteLine("UNO_SAVE_V2");
                writer.WriteLine("HumanPlayerName=" + snapshot.Settings.HumanPlayerName);
                writer.WriteLine("Mode=" + (int)snapshot.Settings.Mode);
                writer.WriteLine("PlayerCount=" + snapshot.Settings.PlayerCount);
                writer.WriteLine("Difficulty=" + (int)snapshot.Settings.Difficulty);
                writer.WriteLine("TargetScore=" + snapshot.Settings.TargetScore);
                writer.WriteLine("EnableWild4Challenge=" + snapshot.Settings.EnableWild4Challenge);
                writer.WriteLine("AllowDrawStacking=" + snapshot.Settings.AllowDrawStacking);
                writer.WriteLine("EnableSoundEffects=" + snapshot.Settings.EnableSoundEffects);
                writer.WriteLine("AiDelayMs=" + snapshot.Settings.AiDelayMs);
                writer.WriteLine("Theme=" + (int)snapshot.Settings.Theme);
                writer.WriteLine("CurrentRound=" + snapshot.CurrentRound);
                writer.WriteLine("CurrentPlayerIndex=" + snapshot.CurrentPlayerIndex);
                writer.WriteLine("TurnDirection=" + snapshot.TurnDirection);
                writer.WriteLine("ActiveColor=" + (int)snapshot.ActiveColor);
                writer.WriteLine("PendingDrawCount=" + snapshot.PendingDrawCount);
                writer.WriteLine("HasDrawnThisTurn=" + snapshot.HasDrawnThisTurn);
                writer.WriteLine("Deck=" + SerializeCardList(snapshot.DeckCardsTopToBottom));
                writer.WriteLine("Discard=" + SerializeCardList(snapshot.DiscardCardsTopToBottom));
                writer.WriteLine("PlayerEntries=" + snapshot.Players.Count);

                for (int i = 0; i < snapshot.Players.Count; i++)
                {
                    SavedPlayerData p = snapshot.Players[i];
                    writer.WriteLine(string.Format(
                        "Player={0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}",
                        (p.Name ?? "Player").Replace("|", " "),
                        p.IsHuman,
                        (int)p.Difficulty,
                        p.TotalScore,
                        p.RoundsWon,
                        p.UnoCalled,
                        p.VulnerableToUnoCatch,
                        SerializeCardList(p.Hand)));
                }
            }
        }

        public static SavedGameSnapshot LoadGameSnapshot(string filePath)
        {
            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
            if (lines.Length == 0 || lines[0].Trim() != "UNO_SAVE_V2")
            {
                throw new InvalidDataException("This file is not a valid UNO saved game file.");
            }

            SavedGameSnapshot snap = new SavedGameSnapshot();

            for (int i = 1; i < lines.Length; i++)
            {
                string line = lines[i];
                int eq = line.IndexOf('=');
                if (eq <= 0) continue;

                string key = line.Substring(0, eq).Trim();
                string val = line.Substring(eq + 1);

                switch (key)
                {
                    case "HumanPlayerName": snap.Settings.HumanPlayerName = val; break;
                    case "Mode": snap.Settings.Mode = (GameMode)ParseInt(val, 0); break;
                    case "PlayerCount": snap.Settings.PlayerCount = ParseInt(val, 4); break;
                    case "Difficulty": snap.Settings.Difficulty = (AiDifficulty)ParseInt(val, 1); break;
                    case "TargetScore": snap.Settings.TargetScore = ParseInt(val, 500); break;
                    case "EnableWild4Challenge": snap.Settings.EnableWild4Challenge = ParseBool(val, true); break;
                    case "AllowDrawStacking": snap.Settings.AllowDrawStacking = ParseBool(val, false); break;
                    case "EnableSoundEffects": snap.Settings.EnableSoundEffects = ParseBool(val, true); break;
                    case "AiDelayMs": snap.Settings.AiDelayMs = ParseInt(val, 850); break;
                    case "Theme": snap.Settings.Theme = (TableTheme)ParseInt(val, 0); break;
                    case "CurrentRound": snap.CurrentRound = ParseInt(val, 1); break;
                    case "CurrentPlayerIndex": snap.CurrentPlayerIndex = ParseInt(val, 0); break;
                    case "TurnDirection": snap.TurnDirection = ParseInt(val, 1); break;
                    case "ActiveColor": snap.ActiveColor = (UnoColor)ParseInt(val, 0); break;
                    case "PendingDrawCount": snap.PendingDrawCount = ParseInt(val, 0); break;
                    case "HasDrawnThisTurn": snap.HasDrawnThisTurn = ParseBool(val, false); break;
                    case "Deck": snap.DeckCardsTopToBottom = DeserializeCardList(val); break;
                    case "Discard": snap.DiscardCardsTopToBottom = DeserializeCardList(val); break;
                    case "Player":
                        SavedPlayerData player = ParsePlayerLine(val);
                        if (player != null) snap.Players.Add(player);
                        break;
                }
            }

            if (snap.Players.Count < 2 || snap.DiscardCardsTopToBottom.Count == 0)
            {
                throw new InvalidDataException("Saved game file is incomplete or corrupted.");
            }

            return snap;
        }

        private static string SerializeCardList(List<UnoCard> cards)
        {
            if (cards == null || cards.Count == 0) return string.Empty;
            string[] tokens = new string[cards.Count];
            for (int i = 0; i < cards.Count; i++)
            {
                tokens[i] = cards[i].Serialize();
            }
            return string.Join(";", tokens);
        }

        private static List<UnoCard> DeserializeCardList(string raw)
        {
            List<UnoCard> list = new List<UnoCard>();
            if (string.IsNullOrWhiteSpace(raw)) return list;

            string[] tokens = raw.Split(';');
            for (int i = 0; i < tokens.Length; i++)
            {
                UnoCard c = UnoCard.Deserialize(tokens[i]);
                if (c != null) list.Add(c);
            }
            return list;
        }

        private static SavedPlayerData ParsePlayerLine(string raw)
        {
            string[] parts = raw.Split('|');
            if (parts.Length < 8) return null;

            SavedPlayerData p = new SavedPlayerData
            {
                Name = parts[0],
                IsHuman = ParseBool(parts[1], false),
                Difficulty = (AiDifficulty)ParseInt(parts[2], 1),
                TotalScore = ParseInt(parts[3], 0),
                RoundsWon = ParseInt(parts[4], 0),
                UnoCalled = ParseBool(parts[5], false),
                VulnerableToUnoCatch = ParseBool(parts[6], false),
                Hand = DeserializeCardList(parts[7])
            };
            return p;
        }

        private static int ParseInt(string val, int fallback)
        {
            int parsed;
            return int.TryParse(val, out parsed) ? parsed : fallback;
        }

        private static bool ParseBool(string val, bool fallback)
        {
            bool parsed;
            return bool.TryParse(val, out parsed) ? parsed : fallback;
        }
    }
}
