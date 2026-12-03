using System;
using System.Collections.Generic;

namespace UNO_ProgrammedInterphase
{
    // =========================================================================
    // RESULT OBJECTS RETURNED BY UnoGameEngine TO THE UI
    // =========================================================================

    public class PlayCardResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public bool IsError { get; set; }
        public bool RoundWon { get; set; }
        public bool MatchWon { get; set; }
        public UnoPlayer Winner { get; set; }
        public int PointsEarnedThisRound { get; set; }
        public bool NeedsWild4Challenge { get; set; }
        public PendingWild4Challenge ChallengeInfo { get; set; }
        public bool UnoForgottenByPlayer { get; set; }
        public string SoundCue { get; set; } // "card", "action", "wild", "uno", "penalty", "win"
    }

    public class DrawCardResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public bool IsError { get; set; }
        public UnoCard DrawnCard { get; set; }
        public bool CanPlayDrawnCard { get; set; }
        public int TotalCardsDrawn { get; set; }
        public string SoundCue { get; set; }
    }

    public class PendingWild4Challenge
    {
        public UnoPlayer Offender { get; set; }
        public UnoPlayer Victim { get; set; }
        public UnoColor PreviousActiveColor { get; set; }
        public UnoColor ChosenNewColor { get; set; }
        public bool OffenderWasGuilty { get; set; }
        public List<UnoCard> OffenderHandSnapshot { get; set; }
    }

    public class CatchUnoResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public UnoPlayer CaughtPlayer { get; set; }
    }

    /// <summary>
    /// Core UNO Game Engine encapsulating official rules, deck/discard stacks,
    /// turn rotation, scoring, Wild +4 challenges, UNO catching, AI turns, and serialization.
    /// Completely decoupled from WinForms UI controls.
    /// </summary>
    public class UnoGameEngine
    {
        private static readonly string[] DefaultAiNames = new string[] { "Maya", "Leo", "Noor" };
        private static readonly string[] DefaultHumanNames = new string[] { "Player 1", "Player 2", "Player 3", "Player 4" };

        public UnoDeck Deck { get; private set; }
        public Stack<UnoCard> DiscardStack { get; private set; }
        public List<UnoPlayer> Players { get; private set; }
        public GameSettings Settings { get; set; }
        public UnoGameStats Stats { get; set; }
        public LeaderboardBST Leaderboard { get; set; }
        public MoveHistoryLog MoveLog { get; private set; }

        public int CurrentRound { get; private set; }
        public int CurrentPlayerIndex { get; private set; }
        public int TurnDirection { get; private set; } // +1 = Clockwise, -1 = Counter-Clockwise
        public UnoColor ActiveColor { get; private set; }
        public int PendingDrawCount { get; private set; }
        public bool HasDrawnThisTurn { get; private set; }
        public UnoCard DrawnCardThisTurn { get; private set; }
        public bool IsRoundOver { get; private set; }
        public bool NeedsInitialWildColor { get; private set; }

        public UnoPlayer CurrentPlayer
        {
            get { return (Players != null && Players.Count > 0) ? Players[CurrentPlayerIndex] : null; }
        }

        public UnoCard TopDiscard
        {
            get { return (DiscardStack != null && DiscardStack.Count > 0) ? DiscardStack.Peek() : null; }
        }

        public UnoGameEngine()
        {
            Deck = new UnoDeck();
            DiscardStack = new Stack<UnoCard>();
            Players = new List<UnoPlayer>();
            Settings = new GameSettings();
            Stats = FileStorageService.LoadStats();
            Leaderboard = FileStorageService.LoadLeaderboardTree();
            MoveLog = new MoveHistoryLog(100);
            CurrentRound = 1;
            TurnDirection = 1;
            ActiveColor = UnoColor.Red;
        }

        // ---------------------------------------------------------------------
        // MATCH & ROUND INITIALIZATION (Official Setup Rules)
        // ---------------------------------------------------------------------

        public string StartNewMatch(GameSettings newSettings)
        {
            if (newSettings != null)
            {
                Settings = newSettings;
            }

            Players.Clear();
            string mainName = string.IsNullOrWhiteSpace(Settings.HumanPlayerName) ? "You" : Settings.HumanPlayerName.Trim();

            if (Settings.Mode == GameMode.SinglePlayerVsAI)
            {
                Players.Add(new HumanPlayer(mainName));
                int aiCount = Math.Max(1, Math.Min(3, Settings.PlayerCount - 1));
                for (int i = 0; i < aiCount; i++)
                {
                    Players.Add(new AiPlayer(DefaultAiNames[i], Settings.Difficulty));
                }
            }
            else
            {
                int count = Math.Max(2, Math.Min(4, Settings.PlayerCount));
                Players.Add(new HumanPlayer(mainName));
                for (int i = 1; i < count; i++)
                {
                    Players.Add(new HumanPlayer(DefaultHumanNames[i]));
                }
            }

            CurrentRound = 1;
            MoveLog.Reset();
            return StartNewRound(false);
        }

        public string StartNewRound(bool incrementRound)
        {
            if (incrementRound)
            {
                CurrentRound++;
            }

            Deck.Reset();
            DiscardStack.Clear();
            TurnDirection = 1;
            PendingDrawCount = 0;
            HasDrawnThisTurn = false;
            DrawnCardThisTurn = null;
            IsRoundOver = false;
            NeedsInitialWildColor = false;

            for (int i = 0; i < Players.Count; i++)
            {
                Players[i].Hand.Clear();
                Players[i].UnoCalled = false;
                Players[i].VulnerableToUnoCatch = false;
            }

            // Official Setup: Each player draws to determine dealer (highest point value deals)
            int dealerIndex = 0;
            if (CurrentRound == 1)
            {
                int highestVal = -1;
                List<UnoCard> drawCheckCards = new List<UnoCard>();
                for (int i = 0; i < Players.Count; i++)
                {
                    UnoCard testCard = Deck.Draw(DiscardStack);
                    drawCheckCards.Add(testCard);
                    if (testCard != null && testCard.PointValue > highestVal)
                    {
                        highestVal = testCard.PointValue;
                        dealerIndex = i;
                    }
                }
                Deck.Reset(); // Reshuffle full 108-card deck after dealer draw
                MoveLog.AddEntry("Dealer", string.Format("{0} won the dealer draw. Left player goes first!", Players[dealerIndex].Name));
            }
            else
            {
                dealerIndex = (CurrentRound - 1) % Players.Count;
            }

            // Deal 7 cards to each player
            for (int c = 0; c < 7; c++)
            {
                for (int p = 0; p < Players.Count; p++)
                {
                    UnoCard dealt = Deck.Draw(DiscardStack);
                    if (dealt != null) Players[p].Hand.Add(dealt);
                }
            }

            // Sort human hands initially by color for convenience
            for (int p = 0; p < Players.Count; p++)
            {
                if (Players[p].IsHuman)
                {
                    Players[p].SortHand(HandSortMode.ByColor);
                }
            }

            // First player is to the left of the dealer
            CurrentPlayerIndex = (dealerIndex + 1) % Players.Count;

            // Official Setup: Flip top card of DRAW pile.
            // If Wild Draw 4, return it to the deck, reshuffle, and pick another card.
            UnoCard firstCard = Deck.Draw(DiscardStack);
            while (firstCard != null && firstCard.Value == "Wild +4")
            {
                Deck.ReturnAndShuffle(firstCard);
                firstCard = Deck.Draw(DiscardStack);
            }

            if (firstCard == null)
            {
                Deck.Reset();
                firstCard = Deck.Draw(DiscardStack);
            }

            DiscardStack.Push(firstCard);
            Stats.RoundsPlayed++;
            FileStorageService.SaveStats(Stats);

            string introMessage;

            if (firstCard.Value == "Wild")
            {
                ActiveColor = UnoColor.Red;
                if (CurrentPlayer.IsHuman)
                {
                    NeedsInitialWildColor = true;
                    introMessage = string.Format("Round {0}: Starting card is WILD! {1}, pick the starting color.", CurrentRound, CurrentPlayer.Name);
                }
                else
                {
                    AiPlayer ai = CurrentPlayer as AiPlayer;
                    ActiveColor = ai != null ? ai.ChooseWildColor() : UnoColor.Red;
                    introMessage = string.Format("Round {0}: Starting card is WILD! {1} chose {2}.", CurrentRound, CurrentPlayer.Name, ActiveColor);
                }
            }
            else
            {
                ActiveColor = firstCard.Color;
                introMessage = string.Format("Round {0} started! Top card: {1}.", CurrentRound, firstCard);

                // Official first-card action rules (PDF Page 2)
                if (firstCard.Value == "Skip")
                {
                    string skipped = CurrentPlayer.Name;
                    AdvanceTurn(1);
                    introMessage += string.Format(" {0} is skipped! {1}'s turn.", skipped, CurrentPlayer.Name);
                }
                else if (firstCard.Value == "Reverse")
                {
                    TurnDirection = -1;
                    CurrentPlayerIndex = dealerIndex; // Dealer plays first when Reverse is flipped
                    introMessage += string.Format(" Direction reversed! {0} plays first.", CurrentPlayer.Name);
                }
                else if (firstCard.Value == "+2")
                {
                    UnoPlayer victim = CurrentPlayer;
                    DrawMultipleCards(victim, 2);
                    AdvanceTurn(1);
                    introMessage += string.Format(" {0} draws 2 and loses turn! {1}'s turn.", victim.Name, CurrentPlayer.Name);
                }
                else
                {
                    introMessage += string.Format(" {0}'s turn.", CurrentPlayer.Name);
                }
            }

            MoveLog.AddEntry("Round " + CurrentRound, introMessage, firstCard.Color);
            return introMessage;
        }

        public void SetInitialWildColor(UnoColor chosen)
        {
            ActiveColor = chosen;
            NeedsInitialWildColor = false;
            MoveLog.AddEntry(CurrentPlayer.Name, string.Format("Chose starting color {0} for initial Wild.", chosen), chosen);
        }

        // ---------------------------------------------------------------------
        // PLAYER ACTIONS: PLAY CARD, DRAW, PASS, CALL UNO, CATCH UNO
        // ---------------------------------------------------------------------

        public PlayCardResult PlayCard(UnoCard card, UnoColor? chosenWildColor = null)
        {
            PlayCardResult result = new PlayCardResult();
            UnoPlayer player = CurrentPlayer;

            if (IsRoundOver || player == null || card == null)
            {
                result.Success = false;
                result.IsError = true;
                result.Message = "Round is not active.";
                return result;
            }

            if (!player.Hand.Contains(card))
            {
                result.Success = false;
                result.IsError = true;
                result.Message = "Card is not in the active player's hand.";
                return result;
            }

            // Official Reneging Rule: After drawing, you may only play the exact drawn card
            if (HasDrawnThisTurn && card != DrawnCardThisTurn)
            {
                result.Success = false;
                result.IsError = true;
                result.Message = "Reneging rule: After drawing, you may only play the card you just drew (or Pass Turn).";
                return result;
            }

            if (!card.CanPlayOn(TopDiscard, ActiveColor, PendingDrawCount, Settings.AllowDrawStacking))
            {
                result.Success = false;
                result.IsError = true;
                if (PendingDrawCount > 0)
                {
                    result.Message = string.Format("You must stack a matching Draw card or click DRAW to take +{0} cards!", PendingDrawCount);
                }
                else
                {
                    result.Message = string.Format("Cannot play {0}! Match color ({1}) or symbol ({2}).", card, ActiveColor, TopDiscard.Value);
                }
                return result;
            }

            // Official UNO Rule: Starting a turn closes any prior player's UNO catch window
            ClearOtherPlayersUnoVulnerability(player);

            // Capture Wild +4 legality BEFORE removing card from hand
            UnoColor previousColor = ActiveColor;
            bool wasWild4Illegal = (card.Value == "Wild +4") && player.HasColorInHand(previousColor);
            List<UnoCard> handSnapshotBeforeWild4 = null;
            if (card.Value == "Wild +4")
            {
                handSnapshotBeforeWild4 = new List<UnoCard>(player.Hand);
                handSnapshotBeforeWild4.Remove(card);
            }

            // Remove card and push onto Discard Stack
            player.Hand.Remove(card);
            DiscardStack.Push(card);
            Stats.CardsPlayedTotal++;

            // Reset turn draw flags
            HasDrawnThisTurn = false;
            DrawnCardThisTurn = null;

            // Update active color
            if (card.IsWild)
            {
                ActiveColor = chosenWildColor.HasValue ? chosenWildColor.Value : UnoColor.Red;
            }
            else
            {
                ActiveColor = card.Color;
            }

            // Check UNO call state when dropping to 1 card
            if (player.CardCount == 1)
            {
                if (!player.IsHuman)
                {
                    AiPlayer ai = player as AiPlayer;
                    if (ai != null && ai.ShouldRememberUno())
                    {
                        player.UnoCalled = true;
                        player.VulnerableToUnoCatch = false;
                        MoveLog.AddEntry(player.Name, "Shouted UNO! (1 card left)");
                    }
                    else
                    {
                        player.UnoCalled = false;
                        player.VulnerableToUnoCatch = true;
                        result.UnoForgottenByPlayer = true;
                    }
                }
                else
                {
                    if (!player.UnoCalled)
                    {
                        // Official PDF rule: vulnerable until caught OR until player catches themselves before next turn!
                        player.VulnerableToUnoCatch = true;
                        result.UnoForgottenByPlayer = true;
                    }
                }
            }
            else if (player.CardCount > 1)
            {
                player.UnoCalled = false;
                player.VulnerableToUnoCatch = false;
            }

            // Check Going Out (0 cards left)
            if (player.CardCount == 0)
            {
                // Official PDF rule: If last card is +2 or Wild +4, next player draws BEFORE scoring
                int endDraw = 0;
                if (card.Value == "+2") endDraw = PendingDrawCount > 0 ? PendingDrawCount + 2 : 2;
                else if (card.Value == "Wild +4") endDraw = PendingDrawCount > 0 ? PendingDrawCount + 4 : 4;

                if (endDraw > 0)
                {
                    UnoPlayer nextPlayer = GetNextPlayer(1);
                    DrawMultipleCards(nextPlayer, endDraw);
                    MoveLog.AddEntry(player.Name, string.Format("Went out with {0}! {1} draws {2} cards before scoring.", card, nextPlayer.Name, endDraw), ActiveColor);
                }
                else
                {
                    MoveLog.AddEntry(player.Name, string.Format("Played {0} and went OUT!", card), ActiveColor);
                }

                PendingDrawCount = 0;
                FinalizeRoundVictory(player, result);
                result.Success = true;
                result.SoundCue = "win";
                return result;
            }

            // Resolve Card Effects
            string effectText = card.IsWild
                ? string.Format("{0} played {1} and chose {2}.", player.Name, card.Value, ActiveColor)
                : string.Format("{0} played {1}.", player.Name, card);

            result.SoundCue = card.IsWild ? "wild" : (card.IsAction ? "action" : "card");

            if (card.Value == "Skip")
            {
                UnoPlayer skipped = GetNextPlayer(1);
                AdvanceTurn(2);
                effectText += string.Format(" {0} is skipped!", skipped.Name);
            }
            else if (card.Value == "Reverse")
            {
                TurnDirection = -TurnDirection;
                if (Players.Count == 2)
                {
                    // Official 2-player rule (PDF Page 4): Reverse acts like Skip!
                    effectText += string.Format(" Reverse acts as Skip in 2-player mode — {0} goes again!", player.Name);
                }
                else
                {
                    AdvanceTurn(1);
                    effectText += " Direction reversed!";
                }
            }
            else if (card.Value == "+2")
            {
                if (Settings.AllowDrawStacking)
                {
                    PendingDrawCount += 2;
                    AdvanceTurn(1);
                    effectText += string.Format(" Stack is now +{0}! {1} must stack or draw.", PendingDrawCount, CurrentPlayer.Name);
                }
                else
                {
                    UnoPlayer victim = GetNextPlayer(1);
                    DrawMultipleCards(victim, 2);
                    AdvanceTurn(2);
                    effectText += string.Format(" {0} draws 2 cards and loses turn!", victim.Name);
                }
            }
            else if (card.Value == "Wild +4")
            {
                if (Settings.AllowDrawStacking)
                {
                    PendingDrawCount += 4;
                    AdvanceTurn(1);
                    effectText += string.Format(" Stack is now +{0}! {1} must stack +4 or draw.", PendingDrawCount, CurrentPlayer.Name);
                }
                else if (Settings.EnableWild4Challenge)
                {
                    UnoPlayer victim = GetNextPlayer(1);
                    result.NeedsWild4Challenge = true;
                    result.ChallengeInfo = new PendingWild4Challenge
                    {
                        Offender = player,
                        Victim = victim,
                        PreviousActiveColor = previousColor,
                        ChosenNewColor = ActiveColor,
                        OffenderWasGuilty = wasWild4Illegal,
                        OffenderHandSnapshot = handSnapshotBeforeWild4
                    };
                    effectText += string.Format(" {0} may Accept (+4) or Challenge!", victim.Name);
                }
                else
                {
                    UnoPlayer victim = GetNextPlayer(1);
                    DrawMultipleCards(victim, 4);
                    AdvanceTurn(2);
                    effectText += string.Format(" {0} draws 4 cards and loses turn!", victim.Name);
                }
            }
            else
            {
                AdvanceTurn(1);
            }

            MoveLog.AddEntry(player.Name, effectText, ActiveColor);

            result.Success = true;
            result.Message = effectText;
            return result;
        }

        /// <summary>
        /// Resolves the official Wild Draw Four Challenge (PDF Page 2 & 4):
        /// - Accept: Victim draws 4 and loses turn.
        /// - Challenge & Offender Guilty: Offender draws 4; Victim takes their turn!
        /// - Challenge & Offender Innocent: Victim draws 6 (4 + 2) and loses turn!
        /// </summary>
        public string ResolveWildDraw4Challenge(PendingWild4Challenge challenge, bool victimChallenged)
        {
            if (challenge == null) return string.Empty;

            string msg;
            if (!victimChallenged)
            {
                DrawMultipleCards(challenge.Victim, 4);
                AdvanceTurn(2);
                msg = string.Format("{0} accepted Wild +4, drew 4 cards, and lost their turn.", challenge.Victim.Name);
            }
            else if (challenge.OffenderWasGuilty)
            {
                DrawMultipleCards(challenge.Offender, 4);
                challenge.Offender.UnoCalled = false;
                challenge.Offender.VulnerableToUnoCatch = false;
                AdvanceTurn(1); // Victim gets to play!
                Stats.ChallengesWon++;
                msg = string.Format("CHALLENGE WON! {0} had a {1} card and drew 4 penalty cards! It is now {2}'s turn.",
                    challenge.Offender.Name, challenge.PreviousActiveColor, challenge.Victim.Name);
            }
            else
            {
                DrawMultipleCards(challenge.Victim, 6);
                AdvanceTurn(2); // Victim loses turn
                Stats.ChallengesLost++;
                msg = string.Format("CHALLENGE FAILED! {0} played legally. {1} drew 6 cards (4 + 2 penalty) and lost their turn!",
                    challenge.Offender.Name, challenge.Victim.Name);
            }

            FileStorageService.SaveStats(Stats);
            MoveLog.AddEntry("Challenge", msg);
            return msg;
        }

        public DrawCardResult DrawCard()
        {
            DrawCardResult result = new DrawCardResult();
            UnoPlayer player = CurrentPlayer;

            if (IsRoundOver || player == null)
            {
                result.Success = false;
                result.IsError = true;
                result.Message = "Round is not active.";
                return result;
            }

            // Starting a turn closes any prior player's UNO catch window
            ClearOtherPlayersUnoVulnerability(player);

            // If a stacked draw penalty is active, player draws the whole stack and ends turn
            if (PendingDrawCount > 0)
            {
                int penalty = PendingDrawCount;
                PendingDrawCount = 0;
                int actual = DrawMultipleCards(player, penalty);
                player.UnoCalled = false;
                player.VulnerableToUnoCatch = false;

                AdvanceTurn(1);
                string stackMsg = string.Format("{0} drew {1} stacked penalty cards! Turn passes to {2}.", player.Name, actual, CurrentPlayer.Name);
                MoveLog.AddEntry(player.Name, stackMsg);

                result.Success = true;
                result.TotalCardsDrawn = actual;
                result.CanPlayDrawnCard = false;
                result.Message = stackMsg;
                result.SoundCue = "penalty";
                return result;
            }

            if (HasDrawnThisTurn)
            {
                result.Success = false;
                result.IsError = true;
                result.Message = "You already drew a card this turn. Play the drawn card or click Pass Turn.";
                return result;
            }

            UnoCard drawn = Deck.Draw(DiscardStack);
            if (drawn == null)
            {
                AdvanceTurn(1);
                result.Success = true;
                result.Message = "No cards left in the deck! Turn passes to " + CurrentPlayer.Name + ".";
                return result;
            }

            player.Hand.Add(drawn);
            player.UnoCalled = false;
            player.VulnerableToUnoCatch = false;
            HasDrawnThisTurn = true;
            DrawnCardThisTurn = drawn;

            bool canPlay = drawn.CanPlayOn(TopDiscard, ActiveColor, 0, Settings.AllowDrawStacking);
            result.Success = true;
            result.DrawnCard = drawn;
            result.TotalCardsDrawn = 1;
            result.CanPlayDrawnCard = canPlay;
            result.SoundCue = "card";

            if (canPlay)
            {
                result.Message = player.IsHuman
                    ? string.Format("{0} drew {1} — it matches! Click it to play or click 'Pass Turn'.", player.Name, drawn)
                    : string.Format("{0} drew a playable card!", player.Name);
                MoveLog.AddEntry(player.Name, "Drew 1 card (playable).");
            }
            else
            {
                string drawnDesc = player.IsHuman ? drawn.ToString() : "1 card";
                AdvanceTurn(1);
                result.Message = string.Format("{0} drew {1} (no match). Turn passes to {2}.", player.Name, drawnDesc, CurrentPlayer.Name);
                MoveLog.AddEntry(player.Name, "Drew 1 card (no match) and passed.");
            }

            return result;
        }

        public string PassTurn()
        {
            UnoPlayer player = CurrentPlayer;
            HasDrawnThisTurn = false;
            DrawnCardThisTurn = null;
            AdvanceTurn(1);
            string msg = string.Format("{0} kept the drawn card and passed. {1}'s turn.", player.Name, CurrentPlayer.Name);
            MoveLog.AddEntry(player.Name, "Passed turn after drawing.");
            return msg;
        }

        public string CallUno(UnoPlayer player)
        {
            if (player == null) return string.Empty;

            if (player.CardCount == 2 || (player.CardCount == 1 && player.VulnerableToUnoCatch))
            {
                player.UnoCalled = true;
                player.VulnerableToUnoCatch = false;
                string msg = string.Format("{0} shouted UNO! Safe from the 4-card penalty.", player.Name);
                MoveLog.AddEntry(player.Name, "Shouted UNO!");
                return msg;
            }

            return "You can call UNO! when you have 2 cards left (or catch yourself at 1 card before being caught).";
        }

        /// <summary>
        /// Returns any player currently vulnerable to being caught for not shouting UNO.
        /// </summary>
        public UnoPlayer GetCatchableUnoPlayer()
        {
            for (int i = 0; i < Players.Count; i++)
            {
                if (Players[i].CardCount == 1 && Players[i].VulnerableToUnoCatch)
                {
                    return Players[i];
                }
            }
            return null;
        }

        /// <summary>
        /// Official UNO Catch Rule (PDF Page 3):
        /// Catching a player who failed to say UNO before the next player begins their turn
        /// forces them to draw 4 penalty cards!
        /// </summary>
        public CatchUnoResult CatchUno(string catcherName)
        {
            CatchUnoResult res = new CatchUnoResult();
            UnoPlayer target = GetCatchableUnoPlayer();

            if (target == null)
            {
                res.Success = false;
                res.Message = "Nobody is currently vulnerable to a UNO catch!";
                return res;
            }

            int drawn = DrawMultipleCards(target, 4);
            target.UnoCalled = false;
            target.VulnerableToUnoCatch = false;
            Stats.UnosCaught++;
            FileStorageService.SaveStats(Stats);

            res.Success = true;
            res.CaughtPlayer = target;
            res.Message = string.Format("CAUGHT! {0} caught {1} forgetting to call UNO! {1} drew {2} penalty cards!", catcherName, target.Name, drawn);
            MoveLog.AddEntry(catcherName, res.Message);
            return res;
        }

        /// <summary>
        /// Uses our MaxHeap heuristic evaluator to recommend the best move for a human player.
        /// </summary>
        public ScoredCardMove GetHintForCurrentPlayer()
        {
            if (CurrentPlayer == null || TopDiscard == null) return null;
            if (HasDrawnThisTurn && DrawnCardThisTurn != null)
            {
                if (DrawnCardThisTurn.CanPlayOn(TopDiscard, ActiveColor, PendingDrawCount, Settings.AllowDrawStacking))
                {
                    return new ScoredCardMove(DrawnCardThisTurn, 100, "Play the card you just drew!");
                }
                return null;
            }

            UnoPlayer next = GetNextPlayer(1);
            return CurrentPlayer.EvaluateBestMove(
                TopDiscard,
                ActiveColor,
                next != null ? next.CardCount : 7,
                PendingDrawCount,
                Settings.AllowDrawStacking,
                AiDifficulty.Strategic);
        }

        public UnoPlayer GetNextPlayer(int stepsAhead = 1)
        {
            if (Players.Count == 0) return null;
            int idx = (CurrentPlayerIndex + (TurnDirection * stepsAhead)) % Players.Count;
            if (idx < 0) idx += Players.Count;
            return Players[idx];
        }

        private void AdvanceTurn(int steps)
        {
            HasDrawnThisTurn = false;
            DrawnCardThisTurn = null;
            if (Players.Count == 0) return;

            CurrentPlayerIndex = (CurrentPlayerIndex + (TurnDirection * steps)) % Players.Count;
            if (CurrentPlayerIndex < 0) CurrentPlayerIndex += Players.Count;
        }

        private void ClearOtherPlayersUnoVulnerability(UnoPlayer actingPlayer)
        {
            for (int i = 0; i < Players.Count; i++)
            {
                if (Players[i] != actingPlayer && Players[i].VulnerableToUnoCatch)
                {
                    // Safe! Next player began their turn without catching them
                    Players[i].VulnerableToUnoCatch = false;
                }
            }
        }

        private int DrawMultipleCards(UnoPlayer target, int count)
        {
            int actual = 0;
            for (int i = 0; i < count; i++)
            {
                UnoCard c = Deck.Draw(DiscardStack);
                if (c != null)
                {
                    target.Hand.Add(c);
                    actual++;
                }
            }
            return actual;
        }

        private void FinalizeRoundVictory(UnoPlayer winner, PlayCardResult result)
        {
            IsRoundOver = true;
            int roundPoints = 0;
            for (int i = 0; i < Players.Count; i++)
            {
                if (Players[i] != winner)
                {
                    roundPoints += Players[i].CalculateHandPoints();
                }
            }

            winner.TotalScore += roundPoints;
            winner.RoundsWon++;

            if (winner.TotalScore > Stats.HighestScore)
            {
                Stats.HighestScore = winner.TotalScore;
            }

            bool matchWon = (Settings.TargetScore <= 1) || (winner.TotalScore >= Settings.TargetScore);

            if (matchWon)
            {
                Stats.GamesPlayed++;
                if (winner.IsHuman && winner == Players[0])
                {
                    Stats.PlayerWins++;
                }
                else
                {
                    Stats.OpponentWins++;
                }

                string modeLabel = Settings.Mode == GameMode.SinglePlayerVsAI
                    ? string.Format("vs AI ({0})", Settings.Difficulty)
                    : string.Format("Pass & Play ({0}P)", Players.Count);

                LeaderboardEntry entry = new LeaderboardEntry(
                    winner.Name,
                    winner.TotalScore,
                    CurrentRound,
                    modeLabel,
                    DateTime.Now);

                Leaderboard.Insert(entry);
                FileStorageService.AppendLeaderboardEntry(entry);
            }

            FileStorageService.SaveStats(Stats);

            result.RoundWon = true;
            result.MatchWon = matchWon;
            result.Winner = winner;
            result.PointsEarnedThisRound = roundPoints;
            result.Message = matchWon
                ? string.Format("{0} won the UNO Championship with {1} points!", winner.Name, winner.TotalScore)
                : string.Format("{0} won Round {1} (+{2} pts -> {3} total)!", winner.Name, CurrentRound, roundPoints, winner.TotalScore);
        }

        // ---------------------------------------------------------------------
        // FULL SAVE & RESUME SNAPSHOT SUPPORT
        // ---------------------------------------------------------------------

        public SavedGameSnapshot CreateSnapshot()
        {
            SavedGameSnapshot snap = new SavedGameSnapshot
            {
                Settings = Settings,
                CurrentRound = CurrentRound,
                CurrentPlayerIndex = CurrentPlayerIndex,
                TurnDirection = TurnDirection,
                ActiveColor = ActiveColor,
                PendingDrawCount = PendingDrawCount,
                HasDrawnThisTurn = HasDrawnThisTurn,
                DeckCardsTopToBottom = Deck.ExportTopToBottom(),
                DiscardCardsTopToBottom = new List<UnoCard>(DiscardStack.ToArray())
            };

            for (int i = 0; i < Players.Count; i++)
            {
                UnoPlayer p = Players[i];
                AiPlayer ai = p as AiPlayer;
                snap.Players.Add(new SavedPlayerData
                {
                    Name = p.Name,
                    IsHuman = p.IsHuman,
                    Difficulty = ai != null ? ai.Difficulty : Settings.Difficulty,
                    TotalScore = p.TotalScore,
                    RoundsWon = p.RoundsWon,
                    UnoCalled = p.UnoCalled,
                    VulnerableToUnoCatch = p.VulnerableToUnoCatch,
                    Hand = new List<UnoCard>(p.Hand)
                });
            }

            return snap;
        }

        public void LoadSnapshot(SavedGameSnapshot snap)
        {
            if (snap == null) throw new ArgumentNullException("snap");

            Settings = snap.Settings ?? new GameSettings();
            CurrentRound = snap.CurrentRound;
            CurrentPlayerIndex = Math.Max(0, Math.Min(snap.CurrentPlayerIndex, snap.Players.Count - 1));
            TurnDirection = snap.TurnDirection == -1 ? -1 : 1;
            ActiveColor = snap.ActiveColor;
            PendingDrawCount = snap.PendingDrawCount;
            HasDrawnThisTurn = false;
            DrawnCardThisTurn = null;
            IsRoundOver = false;
            NeedsInitialWildColor = false;

            Deck.LoadExactOrder(snap.DeckCardsTopToBottom);

            DiscardStack.Clear();
            for (int i = snap.DiscardCardsTopToBottom.Count - 1; i >= 0; i--)
            {
                DiscardStack.Push(snap.DiscardCardsTopToBottom[i]);
            }

            Players.Clear();
            for (int i = 0; i < snap.Players.Count; i++)
            {
                SavedPlayerData pd = snap.Players[i];
                UnoPlayer player = pd.IsHuman
                    ? (UnoPlayer)new HumanPlayer(pd.Name)
                    : (UnoPlayer)new AiPlayer(pd.Name, pd.Difficulty);

                player.TotalScore = pd.TotalScore;
                player.RoundsWon = pd.RoundsWon;
                player.UnoCalled = pd.UnoCalled;
                player.VulnerableToUnoCatch = pd.VulnerableToUnoCatch;
                player.Hand = new List<UnoCard>(pd.Hand);
                Players.Add(player);
            }

            MoveLog.Reset();
            MoveLog.AddEntry("System", string.Format("Loaded saved game (Round {0}, {1}'s turn).", CurrentRound, CurrentPlayer.Name));
        }
    }
}
