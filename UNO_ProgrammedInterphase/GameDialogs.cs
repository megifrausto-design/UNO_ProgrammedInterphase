using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace UNO_ProgrammedInterphase
{
    // =========================================================================
    // MULTI-FORM WINDOWS FORMS DIALOGS
    //  1. NewGameSetupForm      - Match configuration (Mode, Players, AI, Rules)
    //  2. WildColorDialog       - Stylish color picker with player color counts
    //  3. ChallengeDialog       - Official Wild Draw Four Challenge & Hand Reveal
    //  4. StatsLeaderboardForm  - Lifetime Stats + BST Leaderboard + CSV Export
    //  5. RulesForm             - Tabbed Official UNO Rules (unorules.org PDF)
    // =========================================================================

    public class NewGameSetupForm : Form
    {
        private TextBox txtPlayerName;
        private ComboBox cmbMode;
        private NumericUpDown numPlayers;
        private ComboBox cmbDifficulty;
        private ComboBox cmbTargetScore;
        private CheckBox chkWild4Challenge;
        private CheckBox chkStacking;
        private CheckBox chkSounds;

        public GameSettings SelectedSettings { get; private set; }

        public NewGameSetupForm(GameSettings current)
        {
            SelectedSettings = new GameSettings
            {
                HumanPlayerName = current.HumanPlayerName,
                Mode = current.Mode,
                PlayerCount = current.PlayerCount,
                Difficulty = current.Difficulty,
                TargetScore = current.TargetScore,
                EnableWild4Challenge = current.EnableWild4Challenge,
                AllowDrawStacking = current.AllowDrawStacking,
                EnableSoundEffects = current.EnableSoundEffects,
                AiDelayMs = current.AiDelayMs,
                Theme = current.Theme
            };

            InitializeUi();
        }

        private void InitializeUi()
        {
            Text = "New UNO Match Setup";
            Size = new Size(460, 480);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.FromArgb(18, 36, 31);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 10f);

            Label lblTitle = new Label
            {
                Text = "CONFIGURE UNO TOURNAMENT",
                Font = new Font("Segoe UI", 13.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(217, 255, 67),
                Location = new Point(24, 18),
                AutoSize = true
            };
            Controls.Add(lblTitle);

            int y = 62;
            AddLabel("Your Name:", 24, y);
            txtPlayerName = new TextBox
            {
                Location = new Point(190, y - 3),
                Width = 225,
                Text = SelectedSettings.HumanPlayerName,
                BackColor = Color.FromArgb(30, 58, 50),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            Controls.Add(txtPlayerName);

            y += 42;
            AddLabel("Game Mode:", 24, y);
            cmbMode = new ComboBox
            {
                Location = new Point(190, y - 3),
                Width = 225,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbMode.Items.Add("Single Player vs AI");
            cmbMode.Items.Add("Pass-and-Play (Local)");
            cmbMode.SelectedIndex = SelectedSettings.Mode == GameMode.SinglePlayerVsAI ? 0 : 1;
            cmbMode.SelectedIndexChanged += (s, e) =>
            {
                cmbDifficulty.Enabled = (cmbMode.SelectedIndex == 0);
            };
            Controls.Add(cmbMode);

            y += 42;
            AddLabel("Number of Players:", 24, y);
            numPlayers = new NumericUpDown
            {
                Location = new Point(190, y - 3),
                Width = 80,
                Minimum = 2,
                Maximum = 4,
                Value = Math.Max(2, Math.Min(4, SelectedSettings.PlayerCount))
            };
            Controls.Add(numPlayers);

            Label lbl2pHint = new Label
            {
                Text = "(2P uses 1v1 Reverse=Skip)",
                ForeColor = Color.LightGray,
                Font = new Font("Segoe UI", 8.5f),
                Location = new Point(278, y + 2),
                AutoSize = true
            };
            Controls.Add(lbl2pHint);

            y += 42;
            AddLabel("AI Difficulty:", 24, y);
            cmbDifficulty = new ComboBox
            {
                Location = new Point(190, y - 3),
                Width = 225,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Enabled = (SelectedSettings.Mode == GameMode.SinglePlayerVsAI)
            };
            cmbDifficulty.Items.Add("Casual");
            cmbDifficulty.Items.Add("Smart (Recommended)");
            cmbDifficulty.Items.Add("Strategic (Max-Heap AI)");
            cmbDifficulty.SelectedIndex = (int)SelectedSettings.Difficulty;
            Controls.Add(cmbDifficulty);

            y += 42;
            AddLabel("Championship Target:", 24, y);
            cmbTargetScore = new ComboBox
            {
                Location = new Point(190, y - 3),
                Width = 225,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbTargetScore.Items.Add("500 Points (Official)");
            cmbTargetScore.Items.Add("200 Points (Quick Match)");
            cmbTargetScore.Items.Add("Single Round (1 Win)");
            if (SelectedSettings.TargetScore >= 500) cmbTargetScore.SelectedIndex = 0;
            else if (SelectedSettings.TargetScore >= 200) cmbTargetScore.SelectedIndex = 1;
            else cmbTargetScore.SelectedIndex = 2;
            Controls.Add(cmbTargetScore);

            y += 48;
            chkWild4Challenge = new CheckBox
            {
                Text = "Enable Official Wild +4 Challenge Rule",
                Location = new Point(24, y),
                AutoSize = true,
                Checked = SelectedSettings.EnableWild4Challenge
            };
            Controls.Add(chkWild4Challenge);

            y += 30;
            chkStacking = new CheckBox
            {
                Text = "Allow +2 / +4 Stacking (House Rule)",
                Location = new Point(24, y),
                AutoSize = true,
                Checked = SelectedSettings.AllowDrawStacking
            };
            Controls.Add(chkStacking);

            y += 30;
            chkSounds = new CheckBox
            {
                Text = "Enable Sound Effects",
                Location = new Point(24, y),
                AutoSize = true,
                Checked = SelectedSettings.EnableSoundEffects
            };
            Controls.Add(chkSounds);

            Button btnStart = new Button
            {
                Text = "Start Match",
                Location = new Point(190, 385),
                Size = new Size(115, 38),
                BackColor = Color.FromArgb(217, 255, 67),
                ForeColor = Color.FromArgb(18, 36, 31),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnStart.Click += BtnStart_Click;

            Button btnCancel = new Button
            {
                Text = "Cancel",
                Location = new Point(315, 385),
                Size = new Size(100, 38),
                BackColor = Color.FromArgb(42, 68, 60),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.Cancel,
                Cursor = Cursors.Hand
            };

            Controls.Add(btnStart);
            Controls.Add(btnCancel);
            AcceptButton = btnStart;
            CancelButton = btnCancel;
        }

        private void AddLabel(string text, int x, int y)
        {
            Controls.Add(new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                ForeColor = Color.Gainsboro
            });
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            SelectedSettings.HumanPlayerName = string.IsNullOrWhiteSpace(txtPlayerName.Text) ? "You" : txtPlayerName.Text.Trim();
            SelectedSettings.Mode = cmbMode.SelectedIndex == 0 ? GameMode.SinglePlayerVsAI : GameMode.PassAndPlay;
            SelectedSettings.PlayerCount = (int)numPlayers.Value;
            SelectedSettings.Difficulty = (AiDifficulty)cmbDifficulty.SelectedIndex;
            SelectedSettings.TargetScore = cmbTargetScore.SelectedIndex == 0 ? 500 : (cmbTargetScore.SelectedIndex == 1 ? 200 : 1);
            SelectedSettings.EnableWild4Challenge = chkWild4Challenge.Checked;
            SelectedSettings.AllowDrawStacking = chkStacking.Checked;
            SelectedSettings.EnableSoundEffects = chkSounds.Checked;

            DialogResult = DialogResult.OK;
            Close();
        }
    }

    public class WildColorDialog : Form
    {
        public UnoColor ChosenColor { get; private set; }

        public WildColorDialog(string playerName, Dictionary<UnoColor, int> handColorCounts)
        {
            ChosenColor = UnoColor.Red;
            Text = playerName + ": Choose Active Color";
            Size = new Size(410, 270);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            ControlBox = false;
            BackColor = Color.FromArgb(18, 36, 31);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 10f);

            Label lbl = new Label
            {
                Text = "Wild Card Played! Select the color to continue:",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Color.FromArgb(217, 255, 67),
                Location = new Point(22, 16),
                AutoSize = true
            };
            Controls.Add(lbl);

            Label lblTip = new Label
            {
                Text = "Tip: Numbers show how many cards of each color you hold.",
                Font = new Font("Segoe UI", 8.5f),
                ForeColor = Color.Silver,
                Location = new Point(22, 42),
                AutoSize = true
            };
            Controls.Add(lblTip);

            AddColorBtn(UnoColor.Red, "RED", 24, 76, handColorCounts);
            AddColorBtn(UnoColor.Blue, "BLUE", 206, 76, handColorCounts);
            AddColorBtn(UnoColor.Yellow, "YELLOW", 24, 150, handColorCounts);
            AddColorBtn(UnoColor.Green, "GREEN", 206, 150, handColorCounts);
        }

        private void AddColorBtn(UnoColor color, string label, int x, int y, Dictionary<UnoColor, int> counts)
        {
            int qty = (counts != null && counts.ContainsKey(color)) ? counts[color] : 0;
            Button btn = new Button
            {
                Text = string.Format("{0}\n({1} in hand)", label, qty),
                Location = new Point(x, y),
                Size = new Size(165, 60),
                BackColor = UnoCard.GetDisplayColor(color),
                ForeColor = color == UnoColor.Yellow ? Color.Black : Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderColor = Color.White;
            btn.FlatAppearance.BorderSize = 2;
            btn.Click += (s, e) =>
            {
                ChosenColor = color;
                DialogResult = DialogResult.OK;
                Close();
            };
            Controls.Add(btn);
        }
    }

    public class ChallengeDialog : Form
    {
        public bool ChoseToChallenge { get; private set; }

        public ChallengeDialog(PendingWild4Challenge info)
        {
            ChoseToChallenge = false;
            Text = "Wild Draw Four (+4) Challenge!";
            Size = new Size(490, 290);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            ControlBox = false;
            BackColor = Color.FromArgb(22, 28, 38);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 10f);

            Label lblHeader = new Label
            {
                Text = string.Format("{0} played WILD +4 and chose {1}!", info.Offender.Name, info.ChosenNewColor),
                Font = new Font("Segoe UI", 12.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 210, 70),
                Location = new Point(22, 18),
                AutoSize = true
            };
            Controls.Add(lblHeader);

            Label lblBody = new Label
            {
                Text = string.Format(
                    "{0}, do you suspect {1} played Wild +4 illegally (while holding a {2} card)?\n\n" +
                    "• ACCEPT: You draw 4 cards and lose your turn.\n" +
                    "• CHALLENGE: {1} reveals their hand!\n" +
                    "   - If GUILTY (held {2}): {1} draws 4 cards and YOU play!\n" +
                    "   - If INNOCENT: YOU draw 6 cards (4 + 2 penalty) and lose your turn.",
                    info.Victim.Name,
                    info.Offender.Name,
                    info.PreviousActiveColor),
                Location = new Point(22, 56),
                Size = new Size(435, 132),
                ForeColor = Color.Gainsboro
            };
            Controls.Add(lblBody);

            Button btnAccept = new Button
            {
                Text = "Accept (+4 Cards)",
                Location = new Point(55, 198),
                Size = new Size(175, 42),
                BackColor = Color.FromArgb(55, 72, 92),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnAccept.Click += (s, e) =>
            {
                ChoseToChallenge = false;
                DialogResult = DialogResult.OK;
                Close();
            };

            Button btnChallenge = new Button
            {
                Text = "CHALLENGE!",
                Location = new Point(250, 198),
                Size = new Size(175, 42),
                BackColor = Color.FromArgb(215, 55, 55),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnChallenge.Click += (s, e) =>
            {
                ChoseToChallenge = true;
                DialogResult = DialogResult.OK;
                Close();
            };

            Controls.Add(btnAccept);
            Controls.Add(btnChallenge);
        }
    }

    public class StatsLeaderboardForm : Form
    {
        private readonly UnoGameStats stats;
        private readonly LeaderboardBST tree;
        private readonly Dictionary<UnoColor, int> sessionColorAnalytics;
        private TextBox txtSearch;
        private DataGridView gridLeaderboard;

        public bool StatsWereReset { get; private set; }

        public StatsLeaderboardForm(UnoGameStats stats, LeaderboardBST tree, Dictionary<UnoColor, int> sessionColors)
        {
            this.stats = stats;
            this.tree = tree;
            this.sessionColorAnalytics = sessionColors;
            InitializeUi();
            PopulateGrid(string.Empty);
        }

        private void InitializeUi()
        {
            Text = "UNO Statistics & BST Leaderboard";
            Size = new Size(760, 560);
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(680, 480);
            BackColor = Color.FromArgb(18, 36, 31);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 9.5f);

            Label lblTitle = new Label
            {
                Text = "TOURNAMENT STATISTICS & HIGH-SCORE LEADERBOARD",
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Color.FromArgb(217, 255, 67),
                Location = new Point(20, 16),
                AutoSize = true
            };
            Controls.Add(lblTitle);

            // Lifetime summary strip
            Panel pnlStats = new Panel
            {
                Location = new Point(20, 50),
                Size = new Size(704, 108),
                BackColor = Color.FromArgb(26, 52, 45),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            Controls.Add(pnlStats);

            int winRate = stats.GamesPlayed > 0 ? (int)Math.Round(100.0 * stats.PlayerWins / stats.GamesPlayed) : 0;
            Label lblStatsLeft = new Label
            {
                Location = new Point(14, 12),
                Size = new Size(340, 88),
                ForeColor = Color.White,
                Text = string.Format(
                    "Matches Completed: {0}  (Rounds: {1})\n" +
                    "Human Wins: {2}  |  Opponent Wins: {3}  ({4}% Win Rate)\n" +
                    "Highest Match Score: {5} pts  |  Cards Played: {6}",
                    stats.GamesPlayed, stats.RoundsPlayed,
                    stats.PlayerWins, stats.OpponentWins, winRate,
                    stats.HighestScore, stats.CardsPlayedTotal)
            };
            pnlStats.Controls.Add(lblStatsLeft);

            string colorBreakdown = "Session Colors: ";
            if (sessionColorAnalytics != null)
            {
                colorBreakdown += string.Format("R:{0}  B:{1}  Y:{2}  G:{3}  W:{4}",
                    sessionColorAnalytics.ContainsKey(UnoColor.Red) ? sessionColorAnalytics[UnoColor.Red] : 0,
                    sessionColorAnalytics.ContainsKey(UnoColor.Blue) ? sessionColorAnalytics[UnoColor.Blue] : 0,
                    sessionColorAnalytics.ContainsKey(UnoColor.Yellow) ? sessionColorAnalytics[UnoColor.Yellow] : 0,
                    sessionColorAnalytics.ContainsKey(UnoColor.Green) ? sessionColorAnalytics[UnoColor.Green] : 0,
                    sessionColorAnalytics.ContainsKey(UnoColor.Wild) ? sessionColorAnalytics[UnoColor.Wild] : 0);
            }

            Label lblStatsRight = new Label
            {
                Location = new Point(365, 12),
                Size = new Size(330, 88),
                ForeColor = Color.Gainsboro,
                Text = string.Format(
                    "UNOs Caught: {0}\n" +
                    "Wild +4 Challenges: {1} Won / {2} Lost\n" +
                    "{3}\n" +
                    "Last Saved: {4}",
                    stats.UnosCaught, stats.ChallengesWon, stats.ChallengesLost, colorBreakdown, stats.LastSaved)
            };
            pnlStats.Controls.Add(lblStatsRight);

            // Search bar for BST
            Label lblSearch = new Label
            {
                Text = "Filter Leaderboard (Binary Search Tree):",
                Location = new Point(20, 174),
                AutoSize = true,
                ForeColor = Color.Gainsboro
            };
            Controls.Add(lblSearch);

            txtSearch = new TextBox
            {
                Location = new Point(268, 170),
                Width = 220,
                BackColor = Color.FromArgb(30, 58, 50),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            txtSearch.TextChanged += (s, e) => PopulateGrid(txtSearch.Text);
            Controls.Add(txtSearch);

            Label lblBstNote = new Label
            {
                Text = string.Format("BST Nodes: {0} (Reverse In-Order Traversal)", tree.Count),
                Location = new Point(500, 174),
                AutoSize = true,
                ForeColor = Color.FromArgb(165, 215, 195),
                Font = new Font("Segoe UI", 8.5f, FontStyle.Italic)
            };
            Controls.Add(lblBstNote);

            // Leaderboard DataGridView
            gridLeaderboard = new DataGridView
            {
                Location = new Point(20, 204),
                Size = new Size(704, 250),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.FromArgb(24, 46, 40),
                GridColor = Color.FromArgb(45, 80, 70),
                BorderStyle = BorderStyle.None
            };
            gridLeaderboard.EnableHeadersVisualStyles = false;
            gridLeaderboard.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(32, 66, 56);
            gridLeaderboard.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(217, 255, 67);
            gridLeaderboard.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            gridLeaderboard.DefaultCellStyle.BackColor = Color.FromArgb(24, 46, 40);
            gridLeaderboard.DefaultCellStyle.ForeColor = Color.White;
            gridLeaderboard.DefaultCellStyle.SelectionBackColor = Color.FromArgb(48, 102, 82);

            gridLeaderboard.Columns.Add("Rank", "Rank");
            gridLeaderboard.Columns.Add("Winner", "Champion");
            gridLeaderboard.Columns.Add("Score", "Score");
            gridLeaderboard.Columns.Add("Rounds", "Rounds");
            gridLeaderboard.Columns.Add("Mode", "Game Mode");
            gridLeaderboard.Columns.Add("Date", "Date");
            gridLeaderboard.Columns[0].FillWeight = 45;
            gridLeaderboard.Columns[2].FillWeight = 65;
            gridLeaderboard.Columns[3].FillWeight = 60;
            Controls.Add(gridLeaderboard);

            Button btnExport = new Button
            {
                Text = "Export CSV...",
                Location = new Point(20, 468),
                Size = new Size(130, 36),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
                BackColor = Color.FromArgb(45, 92, 78),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnExport.Click += BtnExport_Click;
            Controls.Add(btnExport);

            Button btnClose = new Button
            {
                Text = "Close",
                Location = new Point(614, 468),
                Size = new Size(110, 36),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right,
                BackColor = Color.FromArgb(217, 255, 67),
                ForeColor = Color.FromArgb(18, 36, 31),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                DialogResult = DialogResult.OK,
                Cursor = Cursors.Hand
            };
            Controls.Add(btnClose);
        }

        private void PopulateGrid(string filter)
        {
            gridLeaderboard.Rows.Clear();
            List<LeaderboardEntry> entries = string.IsNullOrWhiteSpace(filter)
                ? tree.GetTopDescending(100)
                : tree.SearchByPlayer(filter);

            for (int i = 0; i < entries.Count; i++)
            {
                LeaderboardEntry e = entries[i];
                gridLeaderboard.Rows.Add(
                    "#" + (i + 1),
                    e.WinnerName,
                    e.Score + " pts",
                    e.RoundsPlayed,
                    e.ModeLabel,
                    e.DateAchieved.ToString("yyyy-MM-dd HH:mm"));
            }
        }

        private void BtnExport_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Export UNO Leaderboard to CSV";
                sfd.Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*";
                sfd.FileName = "UnoLeaderboardExport.csv";
                if (sfd.ShowDialog(this) == DialogResult.OK)
                {
                    FileStorageService.ExportLeaderboardCsv(tree, sfd.FileName);
                    MessageBox.Show("Leaderboard exported successfully!", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
    }

    public class RulesForm : Form
    {
        public RulesForm()
        {
            Text = "Official UNO Rules & Project Info";
            Size = new Size(650, 520);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            BackColor = Color.FromArgb(18, 36, 31);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 10f);

            TabControl tabs = new TabControl
            {
                Location = new Point(14, 14),
                Size = new Size(606, 405)
            };

            tabs.TabPages.Add(CreateTextTab("Setup & Play",
                "OFFICIAL UNO RULES (Classic 108-Card Deck)\r\n\r\n" +
                "SETUP:\r\n" +
                "• Each player draws a card; highest point value is the dealer.\r\n" +
                "• Each player is dealt 7 cards. Play begins to the left of the dealer.\r\n" +
                "• The top card of the Draw Pile starts the Discard Pile.\r\n" +
                "  - Wild Draw 4: Returned to deck, reshuffled, and replaced.\r\n" +
                "  - Wild: First player chooses the starting color.\r\n" +
                "  - Draw 2 / Skip / Reverse: Official starting-card action applies immediately!\r\n\r\n" +
                "MATCHING & RENEGING:\r\n" +
                "• Match the top discard by COLOR, NUMBER, or SYMBOL, or play a Wild.\r\n" +
                "• Reneging: You may draw even if you have a playable card. If the drawn card matches, you may play ONLY that drawn card or click 'Pass Turn'.\r\n\r\n" +
                "TWO PLAYERS (1 VS 1):\r\n" +
                "• Reverse acts like a Skip card (you immediately go again!)."));

            tabs.TabPages.Add(CreateTextTab("Special Cards & Challenges",
                "ACTION & WILD CARDS:\r\n\r\n" +
                "• Draw Two (+2): Next player draws 2 cards and forfeits their turn.\r\n" +
                "• Skip (Ø): Next player loses their turn.\r\n" +
                "• Reverse (⇄): Reverses play direction (Clockwise <-> Counter-Clockwise).\r\n" +
                "• Wild: Play on any card and choose the next active color.\r\n\r\n" +
                "WILD DRAW FOUR (+4) & OFFICIAL CHALLENGE RULE:\r\n" +
                "• Official legality: You may only legally play Wild +4 when you have NO cards matching the current active color.\r\n" +
                "• The next player may ACCEPT (+4) or CHALLENGE!\r\n" +
                "  - If GUILTY: The Wild +4 player draws 4 cards instead, and the challenger plays!\r\n" +
                "  - If INNOCENT: The challenger draws 6 cards (4 + 2 penalty) and loses their turn."));

            tabs.TabPages.Add(CreateTextTab("UNO! & Scoring",
                "SHOUTING 'UNO!' & CATCHING:\r\n\r\n" +
                "• Before playing your second-to-last card, click 'Call UNO!'.\r\n" +
                "• If you forget, you can still catch yourself before another player catches you!\r\n" +
                "• If another player clicks 'CATCH UNO!' before the next turn begins, the player who forgot draws 4 PENALTY CARDS.\r\n" +
                "• Watch the AI opponents — sometimes they forget to call UNO! Click the flashing 'CATCH UNO!' button to penalize them!\r\n\r\n" +
                "GOING OUT & SCORING:\r\n" +
                "• If your last card is +2 or Wild +4, the next player draws those cards BEFORE points are tallied.\r\n" +
                "• Winner scores points for all cards left in opponents' hands:\r\n" +
                "  - Number Cards (0–9): Face Value\r\n" +
                "  - Skip / Reverse / Draw Two: 20 Points\r\n" +
                "  - Wild / Wild Draw Four: 50 Points\r\n" +
                "• First player to reach 500 points wins the Championship!"));

            tabs.TabPages.Add(CreateTextTab("Shortcuts & Project Features",
                "KEYBOARD SHORTCUTS:\r\n" +
                "• Ctrl+N : New Match Setup\r\n" +
                "• Ctrl+R : Restart Current Round\r\n" +
                "• Ctrl+S : Save Full Match State (.uno)\r\n" +
                "• Ctrl+O : Open / Resume Saved Match (.uno)\r\n" +
                "• Ctrl+T : Statistics & BST Leaderboard\r\n" +
                "• F2 / F3 : Sort Hand by Color / by Value\r\n" +
                "• H : Max-Heap Strategy Hint\r\n" +
                "• F1 : Official UNO Rules\r\n\r\n" +
                "TECHNICAL ARCHITECTURE:\r\n" +
                "• OOP Inheritance: UnoPlayer -> HumanPlayer & AiPlayer\r\n" +
                "• Data Structures: Custom MaxHeap<T> (AI & Hints), Custom LeaderboardBST (Rankings), LIFO Stack<UnoCard> (Draw & Discard), Queue<GameMove> & Stack<GameMove> (Move Log), Dictionary<UnoColor, int> (Analytics).\r\n" +
                "• Custom GDI+ Painted Cards + In-Memory WAV Sound Effects."));

            Controls.Add(tabs);

            Button btnClose = new Button
            {
                Text = "Got It!",
                Location = new Point(505, 430),
                Size = new Size(115, 36),
                BackColor = Color.FromArgb(217, 255, 67),
                ForeColor = Color.FromArgb(18, 36, 31),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                DialogResult = DialogResult.OK
            };
            Controls.Add(btnClose);
        }

        private TabPage CreateTextTab(string title, string body)
        {
            TabPage page = new TabPage(title)
            {
                BackColor = Color.FromArgb(24, 48, 42)
            };

            TextBox txt = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(24, 48, 42),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.None,
                Font = new Font("Segoe UI", 9.8f),
                Text = body
            };
            page.Controls.Add(txt);
            return page;
        }
    }
}
