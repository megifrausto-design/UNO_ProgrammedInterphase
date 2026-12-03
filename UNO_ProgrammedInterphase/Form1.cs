using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace UNO_ProgrammedInterphase
{
    public partial class Form1 : Form
    {
        private readonly UnoGameEngine engine = new UnoGameEngine();
        private readonly Random uiRng = new Random();

        private UnoCardControl cardDrawDeck;
        private UnoCardControl cardTopDiscard;
        private UnoCard hintedCard = null;
        private bool catchPulseBright = false;
        private bool passAndPlayHandHidden = false;
        private UnoPlayer lastRevealedHuman = null;

        public Form1()
        {
            InitializeComponent();
            InitializeCenterTableCards();
        }

        private void InitializeCenterTableCards()
        {
            cardDrawDeck = new UnoCardControl
            {
                Location = new Point(115, 68),
                Size = new Size(112, 154),
                IsCardBack = true,
                IsPlayable = true,
                DimUnplayable = false,
                BackSubText = "DRAW"
            };
            cardDrawDeck.Click += CardDrawDeck_Click;
            cardToolTip.SetToolTip(cardDrawDeck, "Click to draw a card from the Draw Pile (LIFO Stack)");

            cardTopDiscard = new UnoCardControl
            {
                Location = new Point(318, 66),
                Size = new Size(114, 154),
                IsCardBack = false,
                IsPlayable = false,
                DimUnplayable = false,
                Cursor = Cursors.Default
            };

            pnlCenterTable.Controls.Add(cardDrawDeck);
            pnlCenterTable.Controls.Add(cardTopDiscard);
            CenterTablePanel();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ApplyTheme(engine.Settings.Theme);
            SyncMenuCheckStates();
            StartMatchAndRefresh(engine.Settings);
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            aiTurnTimer.Stop();
            catchPulseTimer.Stop();
            FileStorageService.SaveStats(engine.Stats);
        }

        private void pnlCenterHost_Resize(object sender, EventArgs e)
        {
            CenterTablePanel();
        }

        private void CenterTablePanel()
        {
            if (pnlCenterHost == null || pnlCenterTable == null) return;
            int x = Math.Max(8, (pnlCenterHost.ClientSize.Width - pnlCenterTable.Width) / 2);
            int y = Math.Max(4, (pnlCenterHost.ClientSize.Height - pnlCenterTable.Height) / 2);
            pnlCenterTable.Location = new Point(x, y);
        }

        // =====================================================================
        // MATCH LIFECYCLE & FULL UI REFRESH
        // =====================================================================

        private void StartMatchAndRefresh(GameSettings settings)
        {
            aiTurnTimer.Stop();
            hintedCard = null;
            passAndPlayHandHidden = false;
            lastRevealedHuman = null;

            string intro = engine.StartNewMatch(settings);
            SoundEffects.Enabled = engine.Settings.EnableSoundEffects;
            SyncMenuCheckStates();
            ApplyTheme(engine.Settings.Theme);

            SetFeedback(intro, Color.FromArgb(217, 255, 67));
            RefreshAllUI();

            HandleInitialWildIfNeeded();
            ScheduleNextTurn();
        }

        private void HandleInitialWildIfNeeded()
        {
            if (engine.NeedsInitialWildColor && engine.CurrentPlayer != null && engine.CurrentPlayer.IsHuman)
            {
                using (WildColorDialog dlg = new WildColorDialog(engine.CurrentPlayer.Name, engine.CurrentPlayer.GetColorDistribution()))
                {
                    dlg.ShowDialog(this);
                    engine.SetInitialWildColor(dlg.ChosenColor);
                    SetFeedback(string.Format("{0} chose {1} to start the round!", engine.CurrentPlayer.Name, dlg.ChosenColor), Color.FromArgb(217, 255, 67));
                    RefreshAllUI();
                }
            }
        }

        private void RefreshAllUI()
        {
            if (engine.Players == null || engine.Players.Count == 0) return;

            UpdateHeaderAndStatusBar();
            UpdateOpponentsBar();
            UpdateCenterTableUI();
            UpdateStandingsAndLog();
            UpdatePlayerHandUI();
            UpdateCatchUnoButtonState();
        }

        private void UpdateHeaderAndStatusBar()
        {
            string targetLabel = engine.Settings.TargetScore <= 1
                ? "Single Round"
                : string.Format("Target: {0} pts", engine.Settings.TargetScore);

            string modeText = engine.Settings.Mode == GameMode.SinglePlayerVsAI
                ? string.Format("vs AI ({0})", engine.Settings.Difficulty)
                : "Pass-and-Play";

            lblMatchInfo.Text = string.Format("Round {0:D2}   |   {1}   |   {2}", engine.CurrentRound, targetLabel, modeText);

            stsRound.Text = string.Format("Round {0:D2}", engine.CurrentRound);
            stsDeck.Text = string.Format("Draw Pile: {0} cards", engine.Deck.RemainingCount);
            stsDiscard.Text = string.Format("Discard Pile: {0}", engine.DiscardStack.Count);
            stsActiveColor.Text = string.Format("Active Color: {0}", engine.ActiveColor.ToString().ToUpper());
            stsActiveColor.BackColor = UnoCard.GetDisplayColor(engine.ActiveColor);
            stsActiveColor.ForeColor = engine.ActiveColor == UnoColor.Yellow ? Color.Black : Color.White;
            stsMode.Text = string.Format("{0} | Challenge: {1} | Stacking: {2}",
                modeText,
                engine.Settings.EnableWild4Challenge ? "ON" : "OFF",
                engine.Settings.AllowDrawStacking ? "ON" : "OFF");
        }

        private void UpdateOpponentsBar()
        {
            tlpOpponents.SuspendLayout();
            tlpOpponents.Controls.Clear();
            tlpOpponents.ColumnStyles.Clear();

            // Determine which players appear in the top opponents bar
            List<UnoPlayer> topPlayers = new List<UnoPlayer>();
            UnoPlayer viewer = GetBottomHandPlayer();
            for (int i = 0; i < engine.Players.Count; i++)
            {
                if (engine.Players[i] != viewer)
                {
                    topPlayers.Add(engine.Players[i]);
                }
            }

            tlpOpponents.ColumnCount = Math.Max(1, topPlayers.Count);
            float colWidth = 100f / tlpOpponents.ColumnCount;

            int progressMax = engine.Settings.TargetScore <= 1 ? 100 : engine.Settings.TargetScore;

            for (int i = 0; i < topPlayers.Count; i++)
            {
                tlpOpponents.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, colWidth));
                UnoPlayer p = topPlayers[i];
                bool isActive = (p == engine.CurrentPlayer && !engine.IsRoundOver);

                Panel card = new Panel
                {
                    Dock = DockStyle.Fill,
                    Margin = new Padding(6, 2, 6, 2),
                    Padding = new Padding(10, 6, 10, 6),
                    BackColor = isActive ? Color.FromArgb(36, 86, 68) : Color.FromArgb(22, 46, 40),
                    BorderStyle = isActive ? BorderStyle.FixedSingle : BorderStyle.None
                };

                Label lblName = new Label
                {
                    AutoSize = true,
                    Location = new Point(10, 6),
                    Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
                    ForeColor = isActive ? Color.FromArgb(217, 255, 67) : Color.White,
                    Text = isActive ? (p.Name + "  (Playing...)") : string.Format("{0} ({1})", p.Name, p.RoleBadge)
                };

                string badgeText = string.Format("{0} Cards   |   {1} pts", p.CardCount, p.TotalScore);
                if (p.CardCount == 1 && p.UnoCalled) badgeText += "   [UNO!]";
                else if (p.CardCount == 1 && p.VulnerableToUnoCatch) badgeText += "   [NO UNO!]";

                Label lblMeta = new Label
                {
                    AutoSize = true,
                    Location = new Point(10, 30),
                    Font = new Font("Segoe UI", 9.5f, p.CardCount == 1 ? FontStyle.Bold : FontStyle.Regular),
                    ForeColor = p.VulnerableToUnoCatch ? Color.Salmon : (p.CardCount == 1 ? Color.Gold : Color.Gainsboro),
                    Text = badgeText
                };

                ProgressBar bar = new ProgressBar
                {
                    Dock = DockStyle.Bottom,
                    Height = 10,
                    Minimum = 0,
                    Maximum = progressMax,
                    Value = Math.Min(progressMax, p.TotalScore),
                    Style = ProgressBarStyle.Continuous
                };

                card.Controls.Add(lblName);
                card.Controls.Add(lblMeta);
                card.Controls.Add(bar);
                tlpOpponents.Controls.Add(card, i, 0);
            }

            tlpOpponents.ResumeLayout(true);
        }

        private void UpdateCenterTableUI()
        {
            UnoPlayer current = engine.CurrentPlayer;

            string dirText = engine.TurnDirection == 1 ? "Clockwise ( -> )" : "Counter-Clockwise ( <- )";
            if (engine.PendingDrawCount > 0)
            {
                lblDirectionBadge.Text = string.Format("STACK ACTIVE: +{0} CARDS PENDING!  |  Direction: {1}", engine.PendingDrawCount, dirText);
                lblDirectionBadge.ForeColor = Color.Salmon;
            }
            else
            {
                lblDirectionBadge.Text = "Direction: " + dirText;
                lblDirectionBadge.ForeColor = Color.LightGray;
            }

            if (current != null)
            {
                lblTurnBanner.Text = current.IsHuman
                    ? (current.Name == "You" ? "YOUR TURN" : current.Name.ToUpper() + "'S TURN")
                    : string.Format("{0} is thinking...", current.Name);
                lblTurnBanner.ForeColor = current.IsHuman ? Color.FromArgb(217, 255, 67) : Color.LightSkyBlue;
            }

            // Update Draw Deck custom control
            cardDrawDeck.BackSubText = engine.PendingDrawCount > 0
                ? string.Format("TAKE +{0}", engine.PendingDrawCount)
                : string.Format("{0} left", engine.Deck.RemainingCount);
            cardDrawDeck.IsPlayable = (current != null && current.IsHuman && !engine.IsRoundOver);
            cardDrawDeck.Invalidate();

            // Update Discard Pile custom control
            cardTopDiscard.Card = engine.TopDiscard;
            cardTopDiscard.WildActiveTint = engine.ActiveColor;
            cardTopDiscard.Invalidate();

            // Active color badge
            lblActiveColorBadge.BackColor = UnoCard.GetDisplayColor(engine.ActiveColor);
            lblActiveColorBadge.ForeColor = engine.ActiveColor == UnoColor.Yellow ? Color.Black : Color.White;
            lblActiveColorBadge.Text = "ACTIVE: " + engine.ActiveColor.ToString().ToUpper();

            // Call UNO button state
            bool canCallUno = current != null && current.IsHuman && !engine.IsRoundOver &&
                              (current.CardCount == 2 || (current.CardCount == 1 && current.VulnerableToUnoCatch));
            if (current != null && current.IsHuman && current.UnoCalled && current.CardCount <= 2)
            {
                btnCallUno.Text = "UNO CALLED!";
                btnCallUno.BackColor = Color.LimeGreen;
                btnCallUno.ForeColor = Color.Black;
            }
            else if (canCallUno)
            {
                btnCallUno.Text = "CALL UNO!";
                btnCallUno.BackColor = Color.FromArgb(255, 220, 45);
                btnCallUno.ForeColor = Color.Black;
            }
            else
            {
                btnCallUno.Text = "Call UNO!";
                btnCallUno.BackColor = Color.FromArgb(52, 82, 72);
                btnCallUno.ForeColor = Color.Silver;
            }

            // Pass Turn button only visible when a human drew a playable card
            btnPassTurn.Visible = (current != null && current.IsHuman && engine.HasDrawnThisTurn && !engine.IsRoundOver);
        }

        private void UpdateCatchUnoButtonState()
        {
            UnoPlayer catchable = engine.GetCatchableUnoPlayer();
            UnoPlayer viewer = GetBottomHandPlayer();

            // Show CATCH UNO button whenever ANY OTHER player forgot to shout UNO
            bool canCatchOpponent = (catchable != null && catchable != viewer && !engine.IsRoundOver);
            btnCatchUno.Visible = canCatchOpponent;

            if (canCatchOpponent)
            {
                btnCatchUno.Text = string.Format("CATCH {0}! (+4)", catchable.Name.ToUpper());
                if (!catchPulseTimer.Enabled) catchPulseTimer.Start();
            }
            else
            {
                catchPulseTimer.Stop();
            }
        }

        private void UpdateStandingsAndLog()
        {
            lvStandings.BeginUpdate();
            lvStandings.Items.Clear();
            for (int i = 0; i < engine.Players.Count; i++)
            {
                UnoPlayer p = engine.Players[i];
                string status = (p == engine.CurrentPlayer && !engine.IsRoundOver)
                    ? "Playing"
                    : (p.CardCount == 1 ? (p.UnoCalled ? "UNO!" : "NO UNO!") : "Waiting");

                ListViewItem item = new ListViewItem(p.Name);
                item.SubItems.Add(p.CardCount.ToString());
                item.SubItems.Add(p.TotalScore.ToString());
                item.SubItems.Add(status);

                if (p == engine.CurrentPlayer && !engine.IsRoundOver)
                {
                    item.ForeColor = Color.FromArgb(217, 255, 67);
                }
                else if (p.VulnerableToUnoCatch)
                {
                    item.ForeColor = Color.Salmon;
                }
                lvStandings.Items.Add(item);
            }
            lvStandings.EndUpdate();

            lstMoveLog.BeginUpdate();
            lstMoveLog.Items.Clear();
            List<GameMove> moves = engine.MoveLog.GetEntriesNewestFirst();
            for (int i = 0; i < moves.Count; i++)
            {
                lstMoveLog.Items.Add(moves[i].ToString());
            }
            lstMoveLog.EndUpdate();
        }

        /// <summary>
        /// In Single Player vs AI, always show the human player's hand at the bottom.
        /// In Pass-and-Play, show the currently active human player's hand (with privacy cover between turns).
        /// </summary>
        private UnoPlayer GetBottomHandPlayer()
        {
            if (engine.Players == null || engine.Players.Count == 0) return null;
            if (engine.Settings.Mode == GameMode.SinglePlayerVsAI)
            {
                return engine.Players[0];
            }
            return engine.CurrentPlayer;
        }

        private void UpdatePlayerHandUI()
        {
            flpPlayerHand.SuspendLayout();
            flpPlayerHand.Controls.Clear();

            UnoPlayer handOwner = GetBottomHandPlayer();
            if (handOwner == null)
            {
                flpPlayerHand.ResumeLayout(true);
                return;
            }

            bool isMyTurn = (handOwner == engine.CurrentPlayer && handOwner.IsHuman && !engine.IsRoundOver);

            // Privacy cover in Pass-and-Play mode when switching humans
            if (engine.Settings.Mode == GameMode.PassAndPlay && passAndPlayHandHidden && isMyTurn)
            {
                lblHandHeader.Text = string.Format("PASS DEVICE TO {0}", handOwner.Name.ToUpper());
                Button btnReveal = new Button
                {
                    Text = string.Format("Click to Reveal {0}'s Hand ({1} Cards)", handOwner.Name, handOwner.CardCount),
                    Size = new Size(380, 74),
                    Margin = new Padding(20, 38, 20, 20),
                    BackColor = Color.FromArgb(217, 255, 67),
                    ForeColor = Color.FromArgb(18, 36, 31),
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 12f, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                btnReveal.Click += (s, e) =>
                {
                    passAndPlayHandHidden = false;
                    lastRevealedHuman = handOwner;
                    UpdatePlayerHandUI();
                };
                flpPlayerHand.Controls.Add(btnReveal);
                flpPlayerHand.ResumeLayout(true);
                return;
            }

            int playableCount = 0;
            for (int i = 0; i < handOwner.Hand.Count; i++)
            {
                UnoCard card = handOwner.Hand[i];
                bool playableNow = isMyTurn &&
                                   card.CanPlayOn(engine.TopDiscard, engine.ActiveColor, engine.PendingDrawCount, engine.Settings.AllowDrawStacking) &&
                                   (!engine.HasDrawnThisTurn || card == engine.DrawnCardThisTurn);

                if (playableNow) playableCount++;

                UnoCardControl cardCtrl = new UnoCardControl
                {
                    Card = card,
                    Size = new Size(96, 144),
                    Margin = new Padding(5, 4, 5, 4),
                    IsPlayable = playableNow,
                    IsHintHighlighted = (hintedCard != null && card == hintedCard),
                    DimUnplayable = isMyTurn,
                    Cursor = playableNow ? Cursors.Hand : Cursors.Default
                };

                string tipText = string.Format("{0} ({1} pts) — {2}",
                    card.ToString(),
                    card.PointValue,
                    playableNow ? "Click to play!" : (isMyTurn ? "Cannot play right now" : "Wait for your turn"));
                cardToolTip.SetToolTip(cardCtrl, tipText);

                UnoCard capturedCard = card;
                cardCtrl.Click += (s, e) => OnHumanCardClicked(capturedCard);
                flpPlayerHand.Controls.Add(cardCtrl);
            }

            string ownerLabel = handOwner.Name == "You" ? "YOUR HAND" : handOwner.Name.ToUpper() + "'S HAND";
            string turnTag = isMyTurn
                ? string.Format("{0} playable", playableCount)
                : "waiting for turn";
            lblHandHeader.Text = string.Format("{0}  —  {1} Cards  |  {2} pts in hand  |  Tournament: {3} pts  ({4})",
                ownerLabel, handOwner.CardCount, handOwner.CalculateHandPoints(), handOwner.TotalScore, turnTag);

            btnSortColor.Enabled = true;
            btnSortValue.Enabled = true;
            btnHint.Enabled = isMyTurn;

            flpPlayerHand.ResumeLayout(true);
        }

        // =====================================================================
        // HUMAN INTERACTIONS
        // =====================================================================

        private void OnHumanCardClicked(UnoCard card)
        {
            if (engine.IsRoundOver || engine.CurrentPlayer == null || !engine.CurrentPlayer.IsHuman)
            {
                SetFeedback("Please wait — it is currently " + engine.CurrentPlayer.Name + "'s turn.", Color.LightSkyBlue);
                return;
            }

            if (!card.CanPlayOn(engine.TopDiscard, engine.ActiveColor, engine.PendingDrawCount, engine.Settings.AllowDrawStacking))
            {
                SetFeedback(string.Format("Cannot play {0}! Match color ({1}) or symbol ({2}).", card, engine.ActiveColor, engine.TopDiscard.Value), Color.Salmon);
                SoundEffects.PlayCue("penalty");
                return;
            }

            if (engine.HasDrawnThisTurn && card != engine.DrawnCardThisTurn)
            {
                SetFeedback("Reneging rule: After drawing, you can only play the drawn card or click 'Pass Turn'.", Color.Salmon);
                SoundEffects.PlayCue("penalty");
                return;
            }

            UnoColor? chosenWild = null;
            if (card.IsWild && engine.CurrentPlayer.CardCount > 1)
            {
                using (WildColorDialog dlg = new WildColorDialog(engine.CurrentPlayer.Name, engine.CurrentPlayer.GetColorDistribution()))
                {
                    dlg.ShowDialog(this);
                    chosenWild = dlg.ChosenColor;
                }
            }

            hintedCard = null;
            PlayCardResult res = engine.PlayCard(card, chosenWild);
            ProcessPlayResult(res);
        }

        private void CardDrawDeck_Click(object sender, EventArgs e)
        {
            if (engine.IsRoundOver || engine.CurrentPlayer == null || !engine.CurrentPlayer.IsHuman)
            {
                return;
            }

            hintedCard = null;
            DrawCardResult res = engine.DrawCard();
            if (res.IsError)
            {
                SetFeedback(res.Message, Color.Salmon);
                SoundEffects.PlayCue("penalty");
                return;
            }

            SoundEffects.PlayCue(res.SoundCue);
            SetFeedback(res.Message, res.CanPlayDrawnCard ? Color.FromArgb(217, 255, 67) : Color.White);

            PreparePassAndPlayTransitionIfNeeded();
            RefreshAllUI();
            ScheduleNextTurn();
        }

        private void btnPassTurn_Click(object sender, EventArgs e)
        {
            if (engine.IsRoundOver || !engine.HasDrawnThisTurn || !engine.CurrentPlayer.IsHuman) return;

            hintedCard = null;
            string msg = engine.PassTurn();
            SetFeedback(msg, Color.White);
            PreparePassAndPlayTransitionIfNeeded();
            RefreshAllUI();
            ScheduleNextTurn();
        }

        private void btnCallUno_Click(object sender, EventArgs e)
        {
            UnoPlayer human = GetBottomHandPlayer();
            if (human == null || engine.IsRoundOver) return;

            string msg = engine.CallUno(human);
            bool success = human.UnoCalled;
            if (success) SoundEffects.PlayCue("uno");
            SetFeedback(msg, success ? Color.FromArgb(217, 255, 67) : Color.Salmon);
            RefreshAllUI();
        }

        private void btnCatchUno_Click(object sender, EventArgs e)
        {
            UnoPlayer catcher = GetBottomHandPlayer();
            if (catcher == null || engine.IsRoundOver) return;

            CatchUnoResult res = engine.CatchUno(catcher.Name);
            if (res.Success)
            {
                SoundEffects.PlayCue("penalty");
                SetFeedback(res.Message, Color.FromArgb(255, 210, 70));
                RefreshAllUI();
            }
        }

        private void btnSortColor_Click(object sender, EventArgs e)
        {
            UnoPlayer viewer = GetBottomHandPlayer();
            if (viewer == null) return;
            viewer.SortHand(HandSortMode.ByColor);
            UpdatePlayerHandUI();
            SetFeedback("Sorted hand by Color.", Color.Gainsboro);
        }

        private void btnSortValue_Click(object sender, EventArgs e)
        {
            UnoPlayer viewer = GetBottomHandPlayer();
            if (viewer == null) return;
            viewer.SortHand(HandSortMode.ByValue);
            UpdatePlayerHandUI();
            SetFeedback("Sorted hand by Value / Action.", Color.Gainsboro);
        }

        private void btnHint_Click(object sender, EventArgs e)
        {
            if (engine.IsRoundOver || engine.CurrentPlayer == null || !engine.CurrentPlayer.IsHuman) return;

            ScoredCardMove best = engine.GetHintForCurrentPlayer();
            if (best == null)
            {
                hintedCard = null;
                SetFeedback("Hint (Max-Heap): No playable cards in hand — click DRAW PILE!", Color.Gold);
            }
            else
            {
                hintedCard = best.Card;
                SetFeedback(string.Format("Hint (Max-Heap Priority {0}): Play {1} — {2}.",
                    best.PriorityScore, best.Card, best.Reason), Color.Gold);
            }
            UpdatePlayerHandUI();
        }

        // =====================================================================
        // PLAY RESOLUTION, WILD +4 CHALLENGE, VICTORY & AI TIMER LOOP
        // =====================================================================

        private void ProcessPlayResult(PlayCardResult res)
        {
            if (!res.Success)
            {
                SetFeedback(res.Message, Color.Salmon);
                return;
            }

            SoundEffects.PlayCue(res.SoundCue);
            SetFeedback(res.Message, res.UnoForgottenByPlayer ? Color.Gold : Color.LightGreen);
            RefreshAllUI();

            // Official Wild +4 Challenge Flow
            if (res.NeedsWild4Challenge && res.ChallengeInfo != null)
            {
                aiTurnTimer.Stop();
                HandleWild4Challenge(res.ChallengeInfo);
                RefreshAllUI();
            }

            if (res.RoundWon)
            {
                aiTurnTimer.Stop();
                ShowRoundOrMatchVictoryDialog(res);
                return;
            }

            PreparePassAndPlayTransitionIfNeeded();
            RefreshAllUI();
            ScheduleNextTurn();
        }

        private void HandleWild4Challenge(PendingWild4Challenge info)
        {
            bool victimChallenged;

            if (info.Victim.IsHuman)
            {
                using (ChallengeDialog dlg = new ChallengeDialog(info))
                {
                    dlg.ShowDialog(this);
                    victimChallenged = dlg.ChoseToChallenge;
                }
            }
            else
            {
                AiPlayer aiVictim = info.Victim as AiPlayer;
                victimChallenged = aiVictim != null && aiVictim.ShouldChallengeWildDraw4(info.Offender.CardCount);
            }

            string outcome = engine.ResolveWildDraw4Challenge(info, victimChallenged);
            SoundEffects.PlayCue(victimChallenged && info.OffenderWasGuilty ? "uno" : "penalty");
            SetFeedback(outcome, Color.FromArgb(255, 215, 90));

            if (victimChallenged)
            {
                string revealed = info.OffenderHandSnapshot != null && info.OffenderHandSnapshot.Count > 0
                    ? string.Join(", ", info.OffenderHandSnapshot)
                    : "(No other cards)";

                MessageBox.Show(
                    string.Format("{0}\n\n{1}'s revealed hand before Wild +4:\n{2}", outcome, info.Offender.Name, revealed),
                    "Wild +4 Challenge Result",
                    MessageBoxButtons.OK,
                    info.OffenderWasGuilty ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
        }

        private void ShowRoundOrMatchVictoryDialog(PlayCardResult res)
        {
            string standings = string.Format("Round Winner: {0} (+{1} pts)\n\nCURRENT TOURNAMENT STANDINGS:\n",
                res.Winner.Name, res.PointsEarnedThisRound);

            for (int i = 0; i < engine.Players.Count; i++)
            {
                UnoPlayer p = engine.Players[i];
                standings += string.Format("• {0}: {1} pts ({2} rounds won)\n", p.Name, p.TotalScore, p.RoundsWon);
            }

            if (res.MatchWon)
            {
                standings += "\nChampion score recorded to the BST Leaderboard & UnoLeaderboard.csv!";
                MessageBox.Show(
                    string.Format("UNO CHAMPIONSHIP WINNER: {0}!\n\n{1}", res.Winner.Name.ToUpper(), standings),
                    "UNO Grand Champion!",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                StartMatchAndRefresh(engine.Settings);
            }
            else
            {
                standings += string.Format("\nFirst player to {0} points wins the tournament!", engine.Settings.TargetScore);
                MessageBox.Show(
                    standings,
                    string.Format("Round {0} Complete", engine.CurrentRound),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                string intro = engine.StartNewRound(true);
                SetFeedback(intro, Color.FromArgb(217, 255, 67));
                RefreshAllUI();
                HandleInitialWildIfNeeded();
                ScheduleNextTurn();
            }
        }

        private void PreparePassAndPlayTransitionIfNeeded()
        {
            if (engine.Settings.Mode == GameMode.PassAndPlay &&
                engine.CurrentPlayer != null &&
                engine.CurrentPlayer.IsHuman &&
                engine.CurrentPlayer != lastRevealedHuman &&
                !engine.HasDrawnThisTurn)
            {
                passAndPlayHandHidden = true;
            }
        }

        private void ScheduleNextTurn()
        {
            aiTurnTimer.Stop();
            if (engine.IsRoundOver || engine.CurrentPlayer == null) return;

            if (!engine.CurrentPlayer.IsHuman)
            {
                aiTurnTimer.Interval = Math.Max(300, engine.Settings.AiDelayMs);
                aiTurnTimer.Start();
            }
        }

        private void aiTurnTimer_Tick(object sender, EventArgs e)
        {
            aiTurnTimer.Stop();
            if (engine.IsRoundOver || engine.CurrentPlayer == null || engine.CurrentPlayer.IsHuman)
            {
                return;
            }

            AiPlayer ai = engine.CurrentPlayer as AiPlayer;
            if (ai == null) return;

            // Check if a previous player forgot to shout UNO (AI catches 65% of the time!)
            UnoPlayer catchable = engine.GetCatchableUnoPlayer();
            if (catchable != null && catchable != ai && uiRng.Next(100) < 65)
            {
                CatchUnoResult catchRes = engine.CatchUno(ai.Name);
                if (catchRes.Success)
                {
                    SoundEffects.PlayCue("penalty");
                    SetFeedback(catchRes.Message, Color.Salmon);
                    RefreshAllUI();
                    aiTurnTimer.Start(); // Brief pause before AI plays its card
                    return;
                }
            }

            // If AI already drew a playable card on the previous tick, play it now
            if (engine.HasDrawnThisTurn && engine.DrawnCardThisTurn != null)
            {
                UnoCard drawn = engine.DrawnCardThisTurn;
                UnoColor? wildColor = drawn.IsWild ? (UnoColor?)ai.ChooseWildColor() : null;
                PlayCardResult drawnPlayRes = engine.PlayCard(drawn, wildColor);
                ProcessPlayResult(drawnPlayRes);
                return;
            }

            // Evaluate optimal card using MaxHeap<ScoredCardMove>
            UnoPlayer nextPlayer = engine.GetNextPlayer(1);
            ScoredCardMove bestMove = ai.ChooseCard(
                engine.TopDiscard,
                engine.ActiveColor,
                nextPlayer != null ? nextPlayer.CardCount : 7,
                engine.PendingDrawCount,
                engine.Settings.AllowDrawStacking);

            if (bestMove != null)
            {
                UnoColor? wildColor = bestMove.Card.IsWild ? (UnoColor?)ai.ChooseWildColor() : null;
                PlayCardResult playRes = engine.PlayCard(bestMove.Card, wildColor);
                ProcessPlayResult(playRes);
            }
            else
            {
                DrawCardResult drawRes = engine.DrawCard();
                SoundEffects.PlayCue(drawRes.SoundCue);
                SetFeedback(drawRes.Message, Color.White);
                RefreshAllUI();

                if (drawRes.CanPlayDrawnCard)
                {
                    // Short pause so user sees AI drew, then AI plays the drawn card
                    aiTurnTimer.Interval = Math.Max(300, engine.Settings.AiDelayMs / 2);
                    aiTurnTimer.Start();
                }
                else
                {
                    ScheduleNextTurn();
                }
            }
        }

        private void catchPulseTimer_Tick(object sender, EventArgs e)
        {
            catchPulseBright = !catchPulseBright;
            btnCatchUno.BackColor = catchPulseBright
                ? Color.FromArgb(240, 48, 48)
                : Color.FromArgb(165, 28, 28);
        }

        // =====================================================================
        // MENU & TOOLBAR HANDLERS
        // =====================================================================

        private void menuNewMatch_Click(object sender, EventArgs e)
        {
            aiTurnTimer.Stop();
            using (NewGameSetupForm setup = new NewGameSetupForm(engine.Settings))
            {
                if (setup.ShowDialog(this) == DialogResult.OK)
                {
                    StartMatchAndRefresh(setup.SelectedSettings);
                }
                else
                {
                    ScheduleNextTurn();
                }
            }
        }

        private void menuRestartRound_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Restart the current round? (Tournament scores are kept.)",
                "Restart Round", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                aiTurnTimer.Stop();
                hintedCard = null;
                string intro = engine.StartNewRound(false);
                SetFeedback(intro, Color.FromArgb(217, 255, 67));
                RefreshAllUI();
                HandleInitialWildIfNeeded();
                ScheduleNextTurn();
            }
        }

        private void menuSaveGame_Click(object sender, EventArgs e)
        {
            aiTurnTimer.Stop();
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Save UNO Match State";
                sfd.Filter = "UNO Saved Match (*.uno)|*.uno|All Files (*.*)|*.*";
                sfd.FileName = string.Format("UnoMatch_Round{0}.uno", engine.CurrentRound);
                if (sfd.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        SavedGameSnapshot snap = engine.CreateSnapshot();
                        FileStorageService.SaveGameSnapshot(snap, sfd.FileName);
                        FileStorageService.SaveStats(engine.Stats);
                        SetFeedback("Match state saved to: " + System.IO.Path.GetFileName(sfd.FileName), Color.LightGreen);
                        MessageBox.Show("Full match state saved! You can resume this exact game anytime via Game -> Load Saved Match.",
                            "Game Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error saving match: " + ex.Message, "Save Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            ScheduleNextTurn();
        }

        private void menuLoadGame_Click(object sender, EventArgs e)
        {
            aiTurnTimer.Stop();
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Load Saved UNO Match";
                ofd.Filter = "UNO Saved Match (*.uno)|*.uno|All Files (*.*)|*.*";
                if (ofd.ShowDialog(this) == DialogResult.OK)
                {
                    try
                    {
                        SavedGameSnapshot snap = FileStorageService.LoadGameSnapshot(ofd.FileName);
                        engine.LoadSnapshot(snap);
                        hintedCard = null;
                        passAndPlayHandHidden = false;
                        SyncMenuCheckStates();
                        ApplyTheme(engine.Settings.Theme);
                        SetFeedback("Resumed saved match: " + System.IO.Path.GetFileName(ofd.FileName), Color.FromArgb(217, 255, 67));
                        RefreshAllUI();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error loading match: " + ex.Message, "Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            ScheduleNextTurn();
        }

        private void menuStatsLeaderboard_Click(object sender, EventArgs e)
        {
            aiTurnTimer.Stop();
            using (StatsLeaderboardForm dlg = new StatsLeaderboardForm(engine.Stats, engine.Leaderboard, engine.MoveLog.GetColorAnalytics()))
            {
                dlg.ShowDialog(this);
            }
            ScheduleNextTurn();
        }

        private void menuExit_Click(object sender, EventArgs e)
        {
            FileStorageService.SaveStats(engine.Stats);
            Application.Exit();
        }

        private void menuToggleSidebar_Click(object sender, EventArgs e)
        {
            pnlSidebar.Visible = menuToggleSidebar.Checked;
            CenterTablePanel();
        }

        private void menuToggleSound_Click(object sender, EventArgs e)
        {
            engine.Settings.EnableSoundEffects = menuToggleSound.Checked;
            SoundEffects.Enabled = menuToggleSound.Checked;
        }

        private void menuRuleChallenge_Click(object sender, EventArgs e)
        {
            engine.Settings.EnableWild4Challenge = menuRuleChallenge.Checked;
            UpdateHeaderAndStatusBar();
            SetFeedback("Official Wild +4 Challenge Rule is now " + (engine.Settings.EnableWild4Challenge ? "ENABLED." : "DISABLED."), Color.Gainsboro);
        }

        private void menuRuleStacking_Click(object sender, EventArgs e)
        {
            engine.Settings.AllowDrawStacking = menuRuleStacking.Checked;
            UpdateHeaderAndStatusBar();
            SetFeedback("House Rule (+2/+4 Stacking) is now " + (engine.Settings.AllowDrawStacking ? "ENABLED." : "DISABLED."), Color.Gainsboro);
        }

        private void menuSpeedFast_Click(object sender, EventArgs e) { SetAiSpeed(450); }
        private void menuSpeedNormal_Click(object sender, EventArgs e) { SetAiSpeed(850); }
        private void menuSpeedSlow_Click(object sender, EventArgs e) { SetAiSpeed(1350); }

        private void SetAiSpeed(int ms)
        {
            engine.Settings.AiDelayMs = ms;
            menuSpeedFast.Checked = (ms == 450);
            menuSpeedNormal.Checked = (ms == 850);
            menuSpeedSlow.Checked = (ms == 1350);
        }

        private void menuThemeEmerald_Click(object sender, EventArgs e) { ApplyTheme(TableTheme.ClassicEmerald); }
        private void menuThemeNavy_Click(object sender, EventArgs e) { ApplyTheme(TableTheme.MidnightNavy); }
        private void menuThemeCrimson_Click(object sender, EventArgs e) { ApplyTheme(TableTheme.RoyalCrimson); }

        private void ApplyTheme(TableTheme theme)
        {
            engine.Settings.Theme = theme;
            menuThemeEmerald.Checked = (theme == TableTheme.ClassicEmerald);
            menuThemeNavy.Checked = (theme == TableTheme.MidnightNavy);
            menuThemeCrimson.Checked = (theme == TableTheme.RoyalCrimson);

            Color felt, darkChrome, headerChrome;
            if (theme == TableTheme.MidnightNavy)
            {
                felt = Color.FromArgb(18, 28, 48);
                darkChrome = Color.FromArgb(12, 20, 36);
                headerChrome = Color.FromArgb(22, 36, 62);
            }
            else if (theme == TableTheme.RoyalCrimson)
            {
                felt = Color.FromArgb(46, 18, 24);
                darkChrome = Color.FromArgb(32, 12, 16);
                headerChrome = Color.FromArgb(58, 22, 30);
            }
            else
            {
                felt = Color.FromArgb(17, 36, 30);
                darkChrome = Color.FromArgb(14, 28, 24);
                headerChrome = Color.FromArgb(20, 42, 36);
            }

            BackColor = felt;
            pnlGameArea.BackColor = felt;
            pnlHeader.BackColor = headerChrome;
            menuStrip1.BackColor = darkChrome;
            statusStrip1.BackColor = darkChrome;
            pnlSidebar.BackColor = darkChrome;
            pnlHandContainer.BackColor = darkChrome;
        }

        private void SyncMenuCheckStates()
        {
            menuToggleSound.Checked = engine.Settings.EnableSoundEffects;
            menuRuleChallenge.Checked = engine.Settings.EnableWild4Challenge;
            menuRuleStacking.Checked = engine.Settings.AllowDrawStacking;
            SetAiSpeed(engine.Settings.AiDelayMs);
        }

        private void btnHeaderRules_Click(object sender, EventArgs e)
        {
            aiTurnTimer.Stop();
            using (RulesForm rules = new RulesForm())
            {
                rules.ShowDialog(this);
            }
            ScheduleNextTurn();
        }

        private void menuAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "UNO Championship — Windows Forms Final Project\n\n" +
                "Syllabus Rubric Coverage:\n" +
                "• Windows Forms Environment: Multi-form responsive UI (Main Table, Setup, Wild Color, Challenge, BST Leaderboard, Tabbed Rules)\n" +
                "• Menu-Driven System: 5-menu MenuStrip with keyboard shortcuts\n" +
                "• OOP Class & Object Instantiation: UnoCard, UnoPlayer -> HumanPlayer / AiPlayer, UnoGameEngine, UnoDeck, MoveHistoryLog\n" +
                "• Windows Form Objects: Custom GDI+ UnoCardControl, MenuStrip, StatusStrip, TableLayoutPanel, FlowLayoutPanel, ListView, ListBox, DataGridView, ProgressBar, Timer, ToolTip, Dialogs\n" +
                "• Data Structures: Custom Binary MaxHeap<T>, Custom Binary Search Tree (LeaderboardBST), LIFO Stacks, FIFO Queue, Dictionary, Arrays\n" +
                "• File Persistence: Full Save/Resume (.uno), Lifetime Stats (.txt), Leaderboard & Export (.csv)\n" +
                "• Extra Polish: Custom GDI+ painted UNO cards, in-memory WAV sound effects, Official Wild +4 Challenge, UNO Catching, and 3 Table Themes!",
                "About UNO Championship",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void SetFeedback(string message, Color color)
        {
            lblFeedback.Text = message;
            lblFeedback.ForeColor = color;
        }
    }
}
