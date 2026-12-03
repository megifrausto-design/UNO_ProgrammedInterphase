# UNO Championship — Feature List for Professor

**Project Name:** `UNO_ProgrammedInterphase` (C# Windows Forms, .NET Framework 4.7.2)  
**Rules Reference:** Official Classic UNO Rules (`unorules.org` — 108-card deck, official action cards, Wild Draw 4 Challenge, UNO call/catch window, Reneging, 2-player Reverse-as-Skip, and 500-point Championship scoring).

---

## Syllabus Rubric Mapping

### 1. Windows Forms Environment (Multi-Form Responsive Application)
- **Main Game Table (`Form1`):** Fully responsive layout using `TableLayoutPanel`, `Dock`, `Anchor`, and dynamic centering — scales cleanly across laptop and desktop screens with zero overlapping controls.
- **New Match Setup Form (`NewGameSetupForm`):** Dedicated configuration dialog for player name, game mode (`Single Player vs AI` or `Pass-and-Play`), 2–4 players, AI difficulty (`Casual`, `Smart`, `Strategic`), championship target score (`500`, `200`, or `Single Round`), and rule toggles.
- **Wild Color Picker (`WildColorDialog`):** Custom color-selection dialog that displays the player's current card count per color as a built-in strategic helper.
- **Wild Draw Four Challenge Dialog (`ChallengeDialog`):** Interactive modal allowing the targeted player to **Accept (+4)** or **Challenge**, revealing the offender's hand to enforce the official +4 / +6 penalty.
- **Statistics & Leaderboard Form (`StatsLeaderboardForm`):** Displays lifetime metrics, session color analytics, a live-filterable `DataGridView` leaderboard backed by a Binary Search Tree, and CSV export.
- **Tabbed Official Rules & Shortcuts Viewer (`RulesForm`):** Four-tab in-app reference guide matching the official UNO rulebook.

### 2. Menu-Driven System
- Five top-level menus in `MenuStrip` with keyboard shortcuts:
  - **Game:** New Match Setup (`Ctrl+N`), Restart Round (`Ctrl+R`), Save Match State (`.uno`, `Ctrl+S`), Load Saved Match (`.uno`, `Ctrl+O`), Statistics & BST Leaderboard (`Ctrl+T`), Exit (`Alt+F4`).
  - **Hand:** Sort by Color (`F2`), Sort by Value (`F3`), Strategy Hint via Max-Heap (`Ctrl+H`).
  - **View:** Table Themes (Classic Emerald, Midnight Navy, Royal Crimson), Toggle Standings/Move Log Sidebar, Toggle Sound Effects.
  - **Rules:** Toggle Official Wild +4 Challenge Rule, Toggle House Rule (+2/+4 Stacking), AI Turn Speed (Fast / Normal / Slow).
  - **Help:** Official UNO Rules & Shortcuts (`F1`), About This Project.

### 3. Class & Object Instantiation (OOP Architecture)
- **Encapsulation & Separation of Concerns:** Game rules are decoupled from the WinForms UI inside `UnoGameEngine`.
- **Inheritance & Polymorphism:** Abstract base class `UnoPlayer` with specialized subclasses `HumanPlayer` and `AiPlayer` (different behaviors for card selection, wild color choice, UNO recall, and Wild +4 challenges).
- **Domain Classes:** `UnoCard` (implements `IComparable<UnoCard>`), `UnoDeck`, `ScoredCardMove`, `GameMove`, `GameSettings`, `UnoGameStats`, `LeaderboardEntry`, `SavedGameSnapshot`, and `UnoCardControl` (custom WinForms `Control` subclass).

### 4. Windows Form Objects
- Uses a wide variety of WinForms controls: Custom GDI+ `UnoCardControl`, `MenuStrip`, `StatusStrip`, `TableLayoutPanel`, `FlowLayoutPanel`, `Panel`, `ListView`, `ListBox`, `DataGridView`, `TabControl`, `ProgressBar`, `ComboBox`, `NumericUpDown`, `CheckBox`, `TextBox`, `Button`, `Label`, `Timer` (AI turns & flashing Catch UNO alert), `ToolTip`, `SaveFileDialog`, and `OpenFileDialog`.

### 5. Custom / User-Defined Functions & Methods
- **Official UNO Rule Mechanics:** Dealer draw setup, first-card action handling (Wild, Skip, Reverse, +2, Wild +4 reshuffle), Reneging rule (only play drawn card or pass), 2-player Reverse-as-Skip, going-out +2/+4 draw before scoring, Wild +4 legality verification & challenge resolution, and UNO call/self-catch/opponent-catch window.
- **AI Heuristic & Hint Engine:** `UnoPlayer.EvaluateBestMove()` scores every playable card based on point value, hand color distribution, opponent card count, and Wild +4 legality.
- **Hand Sorting & Custom GDI+ Rendering:** Custom color/value sorting methods and custom vector card painting (`OnPaint` with rounded rectangles, tilted inner ovals, 4-color Wild quadrants, corner pips, and hover lift).

### 6. Data Structures (`DataStructures.cs`)
- **Custom Binary Max-Heap (`MaxHeap<T>`):** Priority queue (`O(log n)` insert & extract-max) used by `AiPlayer` and the player **Hint** button to select the optimal playable card.
- **Custom Binary Search Tree (`LeaderboardBST`):** Stores championship scores and uses reverse in-order traversal (`Right -> Node -> Left`) to display rankings highest-first with player search filtering.
- **LIFO Stacks (`Stack<UnoCard>` & `Stack<GameMove>`):** Models both the Draw Pile and Discard Pile cleanly, plus recent-turn inspection.
- **FIFO Queue (`Queue<GameMove>`):** Bounded rolling live move history log in the sidebar.
- **Dictionary (`Dictionary<UnoColor, int>`):** Tracks hand color counts (for AI wild color picking and `WildColorDialog` helpers) and session color analytics.
- **Arrays & Lists (`UnoCard[]`, `List<UnoCard>`, `List<UnoPlayer>`):** Used for 108-card deck generation, Fisher-Yates shuffling, and dynamic player hands.

### 7. File Persistence (`FileStorageService.cs`)
- **Full Save & Resume Game State (`*.uno`):** Saves and reloads the complete match state (settings, round, active color, direction, draw/discard stacks, player scores, and exact hands) using `SaveFileDialog` / `OpenFileDialog`.
- **Lifetime Statistics (`UnoGameStats.txt`):** Automatically saves/loads matches played, rounds played, win rates, highest score, UNOs caught, and Wild +4 challenge records.
- **Leaderboard History & Export (`UnoLeaderboard.csv`):** Persists tournament champions into `LeaderboardBST` across sessions and supports exporting ranked standings to CSV.

### 8. Extra Polish ("Feel Free to Be Fancy")
- **Custom GDI+ Painted UNO Cards:** Anti-aliased rounded cards with drop shadows, white tilted ovals, 4-color Wild emblems, playable lime/gold glow borders, hover lift, and UNO card-back draw deck.
- **Synthesized Sound Effects (`SoundEffects.cs`):** Zero-dependency in-memory WAV sound effects for card play, action cards, Wild cards, UNO shout, penalties, and championship victory (toggleable).
- **Catch UNO Mechanic:** AI opponents occasionally forget to shout UNO, triggering a flashing crimson `CATCH [NAME]! (+4)` button so the player can penalize them with 4 cards.
- **Pass-and-Play Privacy Cover:** Local multiplayer hides the next player's hand behind a click-to-reveal screen between turns.
- **3 Selectable Table Themes:** Classic Emerald, Midnight Navy, and Royal Crimson.
