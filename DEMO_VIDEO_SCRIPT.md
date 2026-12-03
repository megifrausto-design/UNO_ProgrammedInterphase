# Software Demonstration Video Script (3–4 Minutes)

Use this checklist while screen-recording your demonstration for your professor so you hit every syllabus rubric item smoothly.

---

### 1. Intro & Main UI Tour (30 seconds)
- Launch `UNO_ProgrammedInterphase` in Visual Studio.
- Point out the responsive **Windows Forms interface**:
  - Top **MenuStrip** (`Game`, `Hand`, `View`, `Rules`, `Help`)
  - Opponent panels with live card counts and **ProgressBars** toward the target score
  - Custom GDI+ painted **UNO cards** (rounded corners, tilted oval, 4-color Wild emblem, playable lime glow, hover lift)
  - Right sidebar with **Tournament Standings (`ListView`)** and **Live Move Log (`ListBox`)**
  - Bottom **StatusStrip** showing Draw Pile stack count, Discard Pile count, and Active Color swatch.

### 2. Multi-Form Setup & AI Opponents (45 seconds)
- Click **Game -> New Match Setup (`Ctrl+N`)**.
- Show the options: Player Name, Single Player vs AI vs. Pass-and-Play, 2–4 Players, AI Difficulty (`Strategic`), Target Score (pick **Single Round** or **200 Points** for a quick demo!), Wild +4 Challenge toggle, and Sound Effects.
- Start the match and play 2–3 turns so the professor sees:
  - AI opponents automatically taking turns on a `Timer` with sound effects and live move logging.
  - Clicking **Sort Color (`F2`)** / **Sort Value (`F3`)** to sort your hand.
  - Clicking **Hint (`Ctrl+H`)** — highlight the feedback bar showing **"Hint (Max-Heap Priority ...)"** and the gold border around the recommended card!

### 3. Official Rules & Fancy Mechanics (60 seconds)
- Demonstrate drawing from the **Draw Pile** (`Stack<UnoCard>`):
  - Mention the **Reneging rule** — if you draw a playable card, you can play ONLY that card or click **Pass Turn**.
- Play a **Wild** or **Wild +4** card to show `WildColorDialog` (with live hand color counts!) and — if triggered — the **Wild Draw Four Challenge** dialog (`ChallengeDialog`).
- Show **Call UNO!** when down to 2 cards (and mention the flashing **CATCH UNO! (+4)** button when an AI forgets to shout UNO).

### 4. File Persistence — Save/Resume & BST Leaderboard (45 seconds)
- Click **Game -> Save Match State (`Ctrl+S`)** and save a `.uno` file via `SaveFileDialog`.
- Make a move or restart, then click **Game -> Load Saved Match (`Ctrl+O`)** to show the exact match state, hands, stacks, and scores restored!
- Open **Game -> Statistics & BST Leaderboard (`Ctrl+T`)**:
  - Show lifetime stats loaded from `UnoGameStats.txt`.
  - Show the `DataGridView` leaderboard populated by **reverse in-order traversal of `LeaderboardBST`** + type in the search box + point out the **Export CSV** button.

### 5. Customization & Wrap-Up (30 seconds)
- Switch **View -> Table Theme** to **Midnight Navy** or **Royal Crimson** to show live theming.
- Open **Help -> Official UNO Rules (`F1`)** to show the 4-tab rules viewer and keyboard shortcuts.
- Open **Help -> About This Project** briefly to summarize all syllabus components covered.
