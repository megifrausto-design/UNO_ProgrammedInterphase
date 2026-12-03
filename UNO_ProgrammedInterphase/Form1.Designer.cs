namespace UNO_ProgrammedInterphase
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuGame = new System.Windows.Forms.ToolStripMenuItem();
            this.menuNewMatch = new System.Windows.Forms.ToolStripMenuItem();
            this.menuRestartRound = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.menuSaveGame = new System.Windows.Forms.ToolStripMenuItem();
            this.menuLoadGame = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.menuStatsLeaderboard = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.menuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHand = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSortByColor = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSortByValue = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHint = new System.Windows.Forms.ToolStripMenuItem();
            this.menuView = new System.Windows.Forms.ToolStripMenuItem();
            this.menuTheme = new System.Windows.Forms.ToolStripMenuItem();
            this.menuThemeEmerald = new System.Windows.Forms.ToolStripMenuItem();
            this.menuThemeNavy = new System.Windows.Forms.ToolStripMenuItem();
            this.menuThemeCrimson = new System.Windows.Forms.ToolStripMenuItem();
            this.menuToggleSidebar = new System.Windows.Forms.ToolStripMenuItem();
            this.menuToggleSound = new System.Windows.Forms.ToolStripMenuItem();
            this.menuRulesRoot = new System.Windows.Forms.ToolStripMenuItem();
            this.menuRuleChallenge = new System.Windows.Forms.ToolStripMenuItem();
            this.menuRuleStacking = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAiSpeed = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSpeedFast = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSpeedNormal = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSpeedSlow = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.menuOfficialRules = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.stsRound = new System.Windows.Forms.ToolStripStatusLabel();
            this.stsDeck = new System.Windows.Forms.ToolStripStatusLabel();
            this.stsDiscard = new System.Windows.Forms.ToolStripStatusLabel();
            this.stsActiveColor = new System.Windows.Forms.ToolStripStatusLabel();
            this.stsMode = new System.Windows.Forms.ToolStripStatusLabel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.lblMatchInfo = new System.Windows.Forms.Label();
            this.btnHeaderNewMatch = new System.Windows.Forms.Button();
            this.btnHeaderStats = new System.Windows.Forms.Button();
            this.btnHeaderRules = new System.Windows.Forms.Button();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblStandingsTitle = new System.Windows.Forms.Label();
            this.lvStandings = new System.Windows.Forms.ListView();
            this.colPlayer = new System.Windows.Forms.ColumnHeader();
            this.colCards = new System.Windows.Forms.ColumnHeader();
            this.colScore = new System.Windows.Forms.ColumnHeader();
            this.colStatus = new System.Windows.Forms.ColumnHeader();
            this.lblLogTitle = new System.Windows.Forms.Label();
            this.lstMoveLog = new System.Windows.Forms.ListBox();
            this.pnlGameArea = new System.Windows.Forms.Panel();
            this.tlpOpponents = new System.Windows.Forms.TableLayoutPanel();
            this.pnlCenterHost = new System.Windows.Forms.Panel();
            this.pnlCenterTable = new System.Windows.Forms.Panel();
            this.lblTurnBanner = new System.Windows.Forms.Label();
            this.lblDirectionBadge = new System.Windows.Forms.Label();
            this.lblDrawCaption = new System.Windows.Forms.Label();
            this.lblDiscardCaption = new System.Windows.Forms.Label();
            this.lblActiveColorBadge = new System.Windows.Forms.Label();
            this.btnCallUno = new System.Windows.Forms.Button();
            this.btnCatchUno = new System.Windows.Forms.Button();
            this.btnPassTurn = new System.Windows.Forms.Button();
            this.pnlHandContainer = new System.Windows.Forms.Panel();
            this.pnlHandHeaderBar = new System.Windows.Forms.Panel();
            this.lblHandHeader = new System.Windows.Forms.Label();
            this.btnSortColor = new System.Windows.Forms.Button();
            this.btnSortValue = new System.Windows.Forms.Button();
            this.btnHint = new System.Windows.Forms.Button();
            this.flpPlayerHand = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlFeedbackBar = new System.Windows.Forms.Panel();
            this.lblFeedback = new System.Windows.Forms.Label();
            this.aiTurnTimer = new System.Windows.Forms.Timer(this.components);
            this.catchPulseTimer = new System.Windows.Forms.Timer(this.components);
            this.cardToolTip = new System.Windows.Forms.ToolTip(this.components);

            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.pnlGameArea.SuspendLayout();
            this.pnlCenterHost.SuspendLayout();
            this.pnlCenterTable.SuspendLayout();
            this.pnlHandContainer.SuspendLayout();
            this.pnlHandHeaderBar.SuspendLayout();
            this.pnlFeedbackBar.SuspendLayout();
            this.SuspendLayout();

            //
            // menuStrip1
            //
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(14, 28, 24);
            this.menuStrip1.ForeColor = System.Drawing.Color.White;
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuGame,
                this.menuHand,
                this.menuView,
                this.menuRulesRoot,
                this.menuHelp
            });
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Dock = System.Windows.Forms.DockStyle.Top;

            // &Game menu
            this.menuGame.ForeColor = System.Drawing.Color.White;
            this.menuGame.Text = "&Game";
            this.menuGame.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuNewMatch,
                this.menuRestartRound,
                this.toolStripSeparator1,
                this.menuSaveGame,
                this.menuLoadGame,
                this.toolStripSeparator2,
                this.menuStatsLeaderboard,
                this.toolStripSeparator3,
                this.menuExit
            });

            this.menuNewMatch.Text = "&New Match Setup...";
            this.menuNewMatch.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N;
            this.menuNewMatch.Click += new System.EventHandler(this.menuNewMatch_Click);

            this.menuRestartRound.Text = "&Restart Current Round";
            this.menuRestartRound.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.R;
            this.menuRestartRound.Click += new System.EventHandler(this.menuRestartRound_Click);

            this.menuSaveGame.Text = "&Save Match State (.uno)...";
            this.menuSaveGame.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S;
            this.menuSaveGame.Click += new System.EventHandler(this.menuSaveGame_Click);

            this.menuLoadGame.Text = "&Load Saved Match (.uno)...";
            this.menuLoadGame.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O;
            this.menuLoadGame.Click += new System.EventHandler(this.menuLoadGame_Click);

            this.menuStatsLeaderboard.Text = "Statistics && BST &Leaderboard...";
            this.menuStatsLeaderboard.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.T;
            this.menuStatsLeaderboard.Click += new System.EventHandler(this.menuStatsLeaderboard_Click);

            this.menuExit.Text = "E&xit";
            this.menuExit.ShortcutKeys = System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.F4;
            this.menuExit.Click += new System.EventHandler(this.menuExit_Click);

            // &Hand menu
            this.menuHand.ForeColor = System.Drawing.Color.White;
            this.menuHand.Text = "&Hand";
            this.menuHand.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuSortByColor,
                this.menuSortByValue,
                this.menuHint
            });

            this.menuSortByColor.Text = "Sort Hand by &Color";
            this.menuSortByColor.ShortcutKeys = System.Windows.Forms.Keys.F2;
            this.menuSortByColor.Click += new System.EventHandler(this.btnSortColor_Click);

            this.menuSortByValue.Text = "Sort Hand by &Value";
            this.menuSortByValue.ShortcutKeys = System.Windows.Forms.Keys.F3;
            this.menuSortByValue.Click += new System.EventHandler(this.btnSortValue_Click);

            this.menuHint.Text = "Strategy &Hint (Max-Heap)";
            this.menuHint.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.H;
            this.menuHint.Click += new System.EventHandler(this.btnHint_Click);

            // &View menu
            this.menuView.ForeColor = System.Drawing.Color.White;
            this.menuView.Text = "&View";
            this.menuView.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuTheme,
                this.menuToggleSidebar,
                this.menuToggleSound
            });

            this.menuTheme.Text = "Table &Theme";
            this.menuTheme.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuThemeEmerald,
                this.menuThemeNavy,
                this.menuThemeCrimson
            });

            this.menuThemeEmerald.Text = "Classic Emerald";
            this.menuThemeEmerald.Checked = true;
            this.menuThemeEmerald.Click += new System.EventHandler(this.menuThemeEmerald_Click);

            this.menuThemeNavy.Text = "Midnight Navy";
            this.menuThemeNavy.Click += new System.EventHandler(this.menuThemeNavy_Click);

            this.menuThemeCrimson.Text = "Royal Crimson";
            this.menuThemeCrimson.Click += new System.EventHandler(this.menuThemeCrimson_Click);

            this.menuToggleSidebar.Text = "Show &Standings && Move Log Sidebar";
            this.menuToggleSidebar.Checked = true;
            this.menuToggleSidebar.CheckOnClick = true;
            this.menuToggleSidebar.Click += new System.EventHandler(this.menuToggleSidebar_Click);

            this.menuToggleSound.Text = "Enable &Sound Effects";
            this.menuToggleSound.Checked = true;
            this.menuToggleSound.CheckOnClick = true;
            this.menuToggleSound.Click += new System.EventHandler(this.menuToggleSound_Click);

            // &Rules menu
            this.menuRulesRoot.ForeColor = System.Drawing.Color.White;
            this.menuRulesRoot.Text = "&Rules";
            this.menuRulesRoot.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuRuleChallenge,
                this.menuRuleStacking,
                this.menuAiSpeed
            });

            this.menuRuleChallenge.Text = "Official Wild +4 &Challenge Rule";
            this.menuRuleChallenge.Checked = true;
            this.menuRuleChallenge.CheckOnClick = true;
            this.menuRuleChallenge.Click += new System.EventHandler(this.menuRuleChallenge_Click);

            this.menuRuleStacking.Text = "House Rule: Allow +2/+4 &Stacking";
            this.menuRuleStacking.Checked = false;
            this.menuRuleStacking.CheckOnClick = true;
            this.menuRuleStacking.Click += new System.EventHandler(this.menuRuleStacking_Click);

            this.menuAiSpeed.Text = "AI Turn &Speed";
            this.menuAiSpeed.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuSpeedFast,
                this.menuSpeedNormal,
                this.menuSpeedSlow
            });

            this.menuSpeedFast.Text = "Fast (450 ms)";
            this.menuSpeedFast.Click += new System.EventHandler(this.menuSpeedFast_Click);

            this.menuSpeedNormal.Text = "Normal (850 ms)";
            this.menuSpeedNormal.Checked = true;
            this.menuSpeedNormal.Click += new System.EventHandler(this.menuSpeedNormal_Click);

            this.menuSpeedSlow.Text = "Slow (1350 ms)";
            this.menuSpeedSlow.Click += new System.EventHandler(this.menuSpeedSlow_Click);

            // &Help menu
            this.menuHelp.ForeColor = System.Drawing.Color.White;
            this.menuHelp.Text = "&Help";
            this.menuHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuOfficialRules,
                this.menuAbout
            });

            this.menuOfficialRules.Text = "Official UNO &Rules && Shortcuts...";
            this.menuOfficialRules.ShortcutKeys = System.Windows.Forms.Keys.F1;
            this.menuOfficialRules.Click += new System.EventHandler(this.btnHeaderRules_Click);

            this.menuAbout.Text = "&About This Project...";
            this.menuAbout.Click += new System.EventHandler(this.menuAbout_Click);

            //
            // statusStrip1
            //
            this.statusStrip1.BackColor = System.Drawing.Color.FromArgb(14, 28, 24);
            this.statusStrip1.ForeColor = System.Drawing.Color.Gainsboro;
            this.statusStrip1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.stsRound,
                this.stsDeck,
                this.stsDiscard,
                this.stsActiveColor,
                this.stsMode
            });
            this.stsRound.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.stsDeck.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.stsDiscard.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.stsActiveColor.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.stsMode.Spring = true;
            this.stsMode.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            //
            // pnlHeader
            //
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(20, 42, 36);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(1280, 56);
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(16, 8, 16, 8);
            this.pnlHeader.Controls.Add(this.btnHeaderRules);
            this.pnlHeader.Controls.Add(this.btnHeaderStats);
            this.pnlHeader.Controls.Add(this.btnHeaderNewMatch);
            this.pnlHeader.Controls.Add(this.lblMatchInfo);
            this.pnlHeader.Controls.Add(this.lblLogo);

            this.lblLogo.AutoSize = true;
            this.lblLogo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.FromArgb(217, 255, 67);
            this.lblLogo.Location = new System.Drawing.Point(16, 12);
            this.lblLogo.Text = "UNO CHAMPIONSHIP";

            this.lblMatchInfo.AutoSize = true;
            this.lblMatchInfo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMatchInfo.ForeColor = System.Drawing.Color.White;
            this.lblMatchInfo.Location = new System.Drawing.Point(270, 18);
            this.lblMatchInfo.Text = "Round 01  |  Target: 500 pts";

            this.btnHeaderNewMatch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnHeaderNewMatch.BackColor = System.Drawing.Color.FromArgb(35, 72, 60);
            this.btnHeaderNewMatch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHeaderNewMatch.ForeColor = System.Drawing.Color.White;
            this.btnHeaderNewMatch.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnHeaderNewMatch.Size = new System.Drawing.Size(112, 34);
            this.btnHeaderNewMatch.Location = new System.Drawing.Point(892, 11);
            this.btnHeaderNewMatch.Text = "New Match";
            this.btnHeaderNewMatch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHeaderNewMatch.Click += new System.EventHandler(this.menuNewMatch_Click);

            this.btnHeaderStats.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnHeaderStats.BackColor = System.Drawing.Color.FromArgb(35, 72, 60);
            this.btnHeaderStats.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHeaderStats.ForeColor = System.Drawing.Color.White;
            this.btnHeaderStats.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnHeaderStats.Size = new System.Drawing.Size(124, 34);
            this.btnHeaderStats.Location = new System.Drawing.Point(1014, 11);
            this.btnHeaderStats.Text = "Leaderboard";
            this.btnHeaderStats.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHeaderStats.Click += new System.EventHandler(this.menuStatsLeaderboard_Click);

            this.btnHeaderRules.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnHeaderRules.BackColor = System.Drawing.Color.FromArgb(35, 72, 60);
            this.btnHeaderRules.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHeaderRules.ForeColor = System.Drawing.Color.White;
            this.btnHeaderRules.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnHeaderRules.Size = new System.Drawing.Size(116, 34);
            this.btnHeaderRules.Location = new System.Drawing.Point(1148, 11);
            this.btnHeaderRules.Text = "Rules / Help";
            this.btnHeaderRules.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHeaderRules.Click += new System.EventHandler(this.btnHeaderRules_Click);

            //
            // pnlSidebar (Right Standings + Move Log)
            //
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(14, 30, 26);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnlSidebar.Width = 300;
            this.pnlSidebar.Padding = new System.Windows.Forms.Padding(10);

            this.lblStandingsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStandingsTitle.Height = 26;
            this.lblStandingsTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblStandingsTitle.ForeColor = System.Drawing.Color.FromArgb(217, 255, 67);
            this.lblStandingsTitle.Text = "TOURNAMENT STANDINGS";

            this.lvStandings.Dock = System.Windows.Forms.DockStyle.Top;
            this.lvStandings.Height = 148;
            this.lvStandings.View = System.Windows.Forms.View.Details;
            this.lvStandings.FullRowSelect = true;
            this.lvStandings.GridLines = false;
            this.lvStandings.BackColor = System.Drawing.Color.FromArgb(22, 44, 38);
            this.lvStandings.ForeColor = System.Drawing.Color.White;
            this.lvStandings.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lvStandings.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.colPlayer.Text = "Player";
            this.colPlayer.Width = 88;
            this.colCards.Text = "Cards";
            this.colCards.Width = 48;
            this.colScore.Text = "Score";
            this.colScore.Width = 58;
            this.colStatus.Text = "Status";
            this.colStatus.Width = 78;
            this.lvStandings.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
                this.colPlayer, this.colCards, this.colScore, this.colStatus
            });

            this.lblLogTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLogTitle.Height = 32;
            this.lblLogTitle.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblLogTitle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblLogTitle.ForeColor = System.Drawing.Color.FromArgb(217, 255, 67);
            this.lblLogTitle.Text = "LIVE MOVE LOG (Queue / Stack)";

            this.lstMoveLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstMoveLog.BackColor = System.Drawing.Color.FromArgb(22, 44, 38);
            this.lstMoveLog.ForeColor = System.Drawing.Color.Gainsboro;
            this.lstMoveLog.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstMoveLog.Font = new System.Drawing.Font("Consolas", 8.5F);
            this.lstMoveLog.HorizontalScrollbar = true;

            // Dock order matters: add Fill first, then Top controls in reverse display order
            this.pnlSidebar.Controls.Add(this.lstMoveLog);
            this.pnlSidebar.Controls.Add(this.lblLogTitle);
            this.pnlSidebar.Controls.Add(this.lvStandings);
            this.pnlSidebar.Controls.Add(this.lblStandingsTitle);

            //
            // pnlGameArea (Opponents + Center Table + Hand Dock)
            //
            this.pnlGameArea.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGameArea.BackColor = System.Drawing.Color.FromArgb(17, 36, 30);

            // Top opponents TableLayoutPanel
            this.tlpOpponents.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpOpponents.Height = 114;
            this.tlpOpponents.Padding = new System.Windows.Forms.Padding(16, 10, 16, 6);
            this.tlpOpponents.RowCount = 1;
            this.tlpOpponents.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));

            // Center Table Host (keeps center table nicely centered on any window size)
            this.pnlCenterHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCenterHost.Controls.Add(this.pnlCenterTable);
            this.pnlCenterHost.Resize += new System.EventHandler(this.pnlCenterHost_Resize);

            this.pnlCenterTable.Size = new System.Drawing.Size(760, 260);
            this.pnlCenterTable.BackColor = System.Drawing.Color.Transparent;

            this.lblTurnBanner.AutoSize = false;
            this.lblTurnBanner.Size = new System.Drawing.Size(760, 32);
            this.lblTurnBanner.Location = new System.Drawing.Point(0, 4);
            this.lblTurnBanner.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTurnBanner.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTurnBanner.ForeColor = System.Drawing.Color.FromArgb(217, 255, 67);
            this.lblTurnBanner.Text = "Your Turn";

            this.lblDirectionBadge.AutoSize = false;
            this.lblDirectionBadge.Size = new System.Drawing.Size(760, 22);
            this.lblDirectionBadge.Location = new System.Drawing.Point(0, 36);
            this.lblDirectionBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDirectionBadge.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDirectionBadge.ForeColor = System.Drawing.Color.LightGray;
            this.lblDirectionBadge.Text = "Direction: Clockwise ->";

            this.lblDrawCaption.AutoSize = false;
            this.lblDrawCaption.Size = new System.Drawing.Size(150, 22);
            this.lblDrawCaption.Location = new System.Drawing.Point(95, 226);
            this.lblDrawCaption.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDrawCaption.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDrawCaption.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblDrawCaption.Text = "DRAW PILE (Click)";

            this.lblDiscardCaption.AutoSize = false;
            this.lblDiscardCaption.Size = new System.Drawing.Size(170, 20);
            this.lblDiscardCaption.Location = new System.Drawing.Point(290, 222);
            this.lblDiscardCaption.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDiscardCaption.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDiscardCaption.ForeColor = System.Drawing.Color.Gainsboro;
            this.lblDiscardCaption.Text = "TOP DISCARD";

            this.lblActiveColorBadge.AutoSize = false;
            this.lblActiveColorBadge.Size = new System.Drawing.Size(148, 28);
            this.lblActiveColorBadge.Location = new System.Drawing.Point(301, 242);
            this.lblActiveColorBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblActiveColorBadge.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblActiveColorBadge.BackColor = System.Drawing.Color.FromArgb(215, 45, 45);
            this.lblActiveColorBadge.ForeColor = System.Drawing.Color.White;
            this.lblActiveColorBadge.Text = "ACTIVE: RED";

            this.btnCallUno.Location = new System.Drawing.Point(515, 72);
            this.btnCallUno.Size = new System.Drawing.Size(195, 50);
            this.btnCallUno.BackColor = System.Drawing.Color.FromArgb(217, 255, 67);
            this.btnCallUno.ForeColor = System.Drawing.Color.FromArgb(18, 36, 31);
            this.btnCallUno.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCallUno.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnCallUno.Text = "Call UNO!";
            this.btnCallUno.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCallUno.Click += new System.EventHandler(this.btnCallUno_Click);

            this.btnCatchUno.Location = new System.Drawing.Point(515, 130);
            this.btnCatchUno.Size = new System.Drawing.Size(195, 44);
            this.btnCatchUno.BackColor = System.Drawing.Color.FromArgb(185, 36, 36);
            this.btnCatchUno.ForeColor = System.Drawing.Color.White;
            this.btnCatchUno.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCatchUno.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.btnCatchUno.Text = "CATCH UNO! (+4)";
            this.btnCatchUno.Visible = false;
            this.btnCatchUno.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCatchUno.Click += new System.EventHandler(this.btnCatchUno_Click);

            this.btnPassTurn.Location = new System.Drawing.Point(515, 182);
            this.btnPassTurn.Size = new System.Drawing.Size(195, 40);
            this.btnPassTurn.BackColor = System.Drawing.Color.FromArgb(42, 72, 62);
            this.btnPassTurn.ForeColor = System.Drawing.Color.White;
            this.btnPassTurn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPassTurn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnPassTurn.Text = "Pass Turn";
            this.btnPassTurn.Visible = false;
            this.btnPassTurn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPassTurn.Click += new System.EventHandler(this.btnPassTurn_Click);

            this.pnlCenterTable.Height = 276;
            this.pnlCenterTable.Controls.Add(this.lblTurnBanner);
            this.pnlCenterTable.Controls.Add(this.lblDirectionBadge);
            this.pnlCenterTable.Controls.Add(this.lblDrawCaption);
            this.pnlCenterTable.Controls.Add(this.lblDiscardCaption);
            this.pnlCenterTable.Controls.Add(this.lblActiveColorBadge);
            this.pnlCenterTable.Controls.Add(this.btnCallUno);
            this.pnlCenterTable.Controls.Add(this.btnCatchUno);
            this.pnlCenterTable.Controls.Add(this.btnPassTurn);

            //
            // pnlHandContainer (Bottom Player Hand + Controls + Feedback)
            //
            this.pnlHandContainer.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlHandContainer.Height = 248;
            this.pnlHandContainer.BackColor = System.Drawing.Color.FromArgb(14, 29, 25);
            this.pnlHandContainer.Padding = new System.Windows.Forms.Padding(16, 6, 16, 6);

            this.pnlHandHeaderBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHandHeaderBar.Size = new System.Drawing.Size(948, 34);

            this.lblHandHeader.AutoSize = true;
            this.lblHandHeader.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblHandHeader.ForeColor = System.Drawing.Color.White;
            this.lblHandHeader.Location = new System.Drawing.Point(0, 6);
            this.lblHandHeader.Text = "YOUR HAND — SELECT A CARD TO PLAY";

            this.btnSortColor.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnSortColor.Size = new System.Drawing.Size(96, 28);
            this.btnSortColor.Location = new System.Drawing.Point(642, 3);
            this.btnSortColor.BackColor = System.Drawing.Color.FromArgb(32, 64, 55);
            this.btnSortColor.ForeColor = System.Drawing.Color.White;
            this.btnSortColor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSortColor.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnSortColor.Text = "Sort Color";
            this.btnSortColor.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSortColor.Click += new System.EventHandler(this.btnSortColor_Click);

            this.btnSortValue.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnSortValue.Size = new System.Drawing.Size(96, 28);
            this.btnSortValue.Location = new System.Drawing.Point(744, 3);
            this.btnSortValue.BackColor = System.Drawing.Color.FromArgb(32, 64, 55);
            this.btnSortValue.ForeColor = System.Drawing.Color.White;
            this.btnSortValue.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSortValue.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnSortValue.Text = "Sort Value";
            this.btnSortValue.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSortValue.Click += new System.EventHandler(this.btnSortValue_Click);

            this.btnHint.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.btnHint.Size = new System.Drawing.Size(96, 28);
            this.btnHint.Location = new System.Drawing.Point(846, 3);
            this.btnHint.BackColor = System.Drawing.Color.FromArgb(205, 165, 32);
            this.btnHint.ForeColor = System.Drawing.Color.Black;
            this.btnHint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHint.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnHint.Text = "Hint";
            this.btnHint.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHint.Click += new System.EventHandler(this.btnHint_Click);

            this.pnlHandHeaderBar.Controls.Add(this.lblHandHeader);
            this.pnlHandHeaderBar.Controls.Add(this.btnSortColor);
            this.pnlHandHeaderBar.Controls.Add(this.btnSortValue);
            this.pnlHandHeaderBar.Controls.Add(this.btnHint);

            this.flpPlayerHand.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpPlayerHand.AutoScroll = true;
            this.flpPlayerHand.WrapContents = false;
            this.flpPlayerHand.BackColor = System.Drawing.Color.Transparent;
            this.flpPlayerHand.Padding = new System.Windows.Forms.Padding(2, 6, 2, 4);

            this.pnlFeedbackBar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFeedbackBar.Height = 32;
            this.pnlFeedbackBar.Controls.Add(this.lblFeedback);

            this.lblFeedback.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFeedback.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblFeedback.ForeColor = System.Drawing.Color.White;
            this.lblFeedback.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblFeedback.Text = "Welcome to UNO Championship! Match color, number, or symbol.";

            this.pnlHandContainer.Controls.Add(this.flpPlayerHand);
            this.pnlHandContainer.Controls.Add(this.pnlHandHeaderBar);
            this.pnlHandContainer.Controls.Add(this.pnlFeedbackBar);

            // Add GameArea child panels in proper docking order
            this.pnlGameArea.Controls.Add(this.pnlCenterHost);
            this.pnlGameArea.Controls.Add(this.tlpOpponents);
            this.pnlGameArea.Controls.Add(this.pnlHandContainer);

            // Timers
            this.aiTurnTimer.Interval = 850;
            this.aiTurnTimer.Tick += new System.EventHandler(this.aiTurnTimer_Tick);

            this.catchPulseTimer.Interval = 420;
            this.catchPulseTimer.Tick += new System.EventHandler(this.catchPulseTimer_Tick);

            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(17, 36, 30);
            this.ClientSize = new System.Drawing.Size(1280, 760);
            this.MinimumSize = new System.Drawing.Size(1020, 670);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "UNO Championship — Windows Forms Project";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);

            // Form-level dock order: Fill first, then Right, then Top (Header -> Menu), then Bottom (StatusStrip)
            this.Controls.Add(this.pnlGameArea);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.statusStrip1);

            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            this.pnlGameArea.ResumeLayout(false);
            this.pnlCenterHost.ResumeLayout(false);
            this.pnlCenterTable.ResumeLayout(false);
            this.pnlHandContainer.ResumeLayout(false);
            this.pnlHandHeaderBar.ResumeLayout(false);
            this.pnlHandHeaderBar.PerformLayout();
            this.pnlFeedbackBar.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuGame;
        private System.Windows.Forms.ToolStripMenuItem menuNewMatch;
        private System.Windows.Forms.ToolStripMenuItem menuRestartRound;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem menuSaveGame;
        private System.Windows.Forms.ToolStripMenuItem menuLoadGame;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem menuStatsLeaderboard;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem menuExit;
        private System.Windows.Forms.ToolStripMenuItem menuHand;
        private System.Windows.Forms.ToolStripMenuItem menuSortByColor;
        private System.Windows.Forms.ToolStripMenuItem menuSortByValue;
        private System.Windows.Forms.ToolStripMenuItem menuHint;
        private System.Windows.Forms.ToolStripMenuItem menuView;
        private System.Windows.Forms.ToolStripMenuItem menuTheme;
        private System.Windows.Forms.ToolStripMenuItem menuThemeEmerald;
        private System.Windows.Forms.ToolStripMenuItem menuThemeNavy;
        private System.Windows.Forms.ToolStripMenuItem menuThemeCrimson;
        private System.Windows.Forms.ToolStripMenuItem menuToggleSidebar;
        private System.Windows.Forms.ToolStripMenuItem menuToggleSound;
        private System.Windows.Forms.ToolStripMenuItem menuRulesRoot;
        private System.Windows.Forms.ToolStripMenuItem menuRuleChallenge;
        private System.Windows.Forms.ToolStripMenuItem menuRuleStacking;
        private System.Windows.Forms.ToolStripMenuItem menuAiSpeed;
        private System.Windows.Forms.ToolStripMenuItem menuSpeedFast;
        private System.Windows.Forms.ToolStripMenuItem menuSpeedNormal;
        private System.Windows.Forms.ToolStripMenuItem menuSpeedSlow;
        private System.Windows.Forms.ToolStripMenuItem menuHelp;
        private System.Windows.Forms.ToolStripMenuItem menuOfficialRules;
        private System.Windows.Forms.ToolStripMenuItem menuAbout;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel stsRound;
        private System.Windows.Forms.ToolStripStatusLabel stsDeck;
        private System.Windows.Forms.ToolStripStatusLabel stsDiscard;
        private System.Windows.Forms.ToolStripStatusLabel stsActiveColor;
        private System.Windows.Forms.ToolStripStatusLabel stsMode;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label lblMatchInfo;
        private System.Windows.Forms.Button btnHeaderNewMatch;
        private System.Windows.Forms.Button btnHeaderStats;
        private System.Windows.Forms.Button btnHeaderRules;
        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblStandingsTitle;
        private System.Windows.Forms.ListView lvStandings;
        private System.Windows.Forms.ColumnHeader colPlayer;
        private System.Windows.Forms.ColumnHeader colCards;
        private System.Windows.Forms.ColumnHeader colScore;
        private System.Windows.Forms.ColumnHeader colStatus;
        private System.Windows.Forms.Label lblLogTitle;
        private System.Windows.Forms.ListBox lstMoveLog;
        private System.Windows.Forms.Panel pnlGameArea;
        private System.Windows.Forms.TableLayoutPanel tlpOpponents;
        private System.Windows.Forms.Panel pnlCenterHost;
        private System.Windows.Forms.Panel pnlCenterTable;
        private System.Windows.Forms.Label lblTurnBanner;
        private System.Windows.Forms.Label lblDirectionBadge;
        private System.Windows.Forms.Label lblDrawCaption;
        private System.Windows.Forms.Label lblDiscardCaption;
        private System.Windows.Forms.Label lblActiveColorBadge;
        private System.Windows.Forms.Button btnCallUno;
        private System.Windows.Forms.Button btnCatchUno;
        private System.Windows.Forms.Button btnPassTurn;
        private System.Windows.Forms.Panel pnlHandContainer;
        private System.Windows.Forms.Panel pnlHandHeaderBar;
        private System.Windows.Forms.Label lblHandHeader;
        private System.Windows.Forms.Button btnSortColor;
        private System.Windows.Forms.Button btnSortValue;
        private System.Windows.Forms.Button btnHint;
        private System.Windows.Forms.FlowLayoutPanel flpPlayerHand;
        private System.Windows.Forms.Panel pnlFeedbackBar;
        private System.Windows.Forms.Label lblFeedback;
        private System.Windows.Forms.Timer aiTurnTimer;
        private System.Windows.Forms.Timer catchPulseTimer;
        private System.Windows.Forms.ToolTip cardToolTip;
    }
}
