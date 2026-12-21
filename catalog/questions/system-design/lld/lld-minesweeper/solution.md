## The question {#question}

Mia plays Minesweeper on a small board of 4 rows and 4 columns. Two of its 16 cells hide a mine, and she can't see which.

Cells are counted from 0, with (0, 0) at the top left. A cell is written (row, column), so (1, 3) is row 1, column 3. Mia's mines are at (0, 1) and (1, 3).

She opens one cell at a time. An open cell shows how many of the cells around it hold a mine. Opening a mine loses the game, and opening every safe cell wins it.

She can put a flag on a closed cell she thinks hides a mine. A flagged cell can't be opened until she takes the flag off.

The tests call one class, made as Minesweeper(4, 4, [[0, 1], [1, 3]]): the rows, the columns and the list of mines. A click is reveal(row, col), which returns how many cells it opened. cell_at(row, col) returns what Mia sees on a cell, # while it is closed.

Four more calls report: mine_count() the mines, safe_left() the safe cells still closed, flags_left() the mines minus the flags, state() playing, won or lost.

Names on this page are Python's. Java writes cellAt, safeLeft and so on.

One problem to keep in mind. Mia has opened (1, 0), a 1, and fifteen cells are closed. When she opens (3, 0), which cells open, and what does the call return? Step 4 answers it.

{{figure: minefield}}

## What we're building {#scope}

Ask before you draw a class.

| You ask | They say |
|---|---|
| How is the board given, and what if a mine is listed twice or off the board? | Rows and columns, and the mines as (row, column) pairs. A bad pair is skipped (step 1). |
| Which cells count as a cell's neighbours? | Up to eight around it, the diagonals included, never the cell itself. |
| What does opening a cell return, and what does the player see on a cell? | How many cells opened in that call. A cell shows # while closed, its number 0 to 8 once open, * for an open mine, F for a flag, and the empty string off the board. |
| What happens on a call that can't be done? | It returns 0, false or the empty string, and changes nothing. Nothing throws. |
| When is the game won or lost? | Lost when a mine is opened; the other mines stay closed. Won when the last safe cell opens. After either, nothing changes any more. The words are playing, won and lost. |
| What do flags do? | A flag goes on a closed cell, and a flagged cell can't be opened until the flag comes off. flags_left is the mines minus the flags, and may go below 0. |
| Can the player open everything around a number at once? | Yes. We call that move a chord: on an open number whose count of flags around it matches it, it opens the other closed neighbours, and returns how many opened. |
| Is anything random or timed, and can two calls come at once? | No. The mines are given and there is no clock. For this design, calls come one at a time. Expect a rule about the first click later. |

The code on this page is the reference: the tested code, in Java and Python. Where a step says side run, we ran a changed copy of it. It has no disk, no clock and no lock, a guard that lets only one call run at a time. So every claim here holds for one call at a time.

So we build six things.

- Build the board from its size and its list of mines, skipping pairs that don't fit.
- Open a cell, and with a 0 the whole region around it, and say how many cells opened.
- Say what the player sees on each cell, and how many mines and closed safe cells there are.
- Lose on a mine and win on the last safe cell, and refuse every call after either.
- Let the player place flags that keep a cell from opening, and open around a number whose flags match it.
- Keep the first click off a mine when the player turns that rule on.

Three promises sit above them. A refused call returns 0, false or the empty string, never throws, and changes nothing. The same calls always give the same answers. And a board with no mines opens in one call, even at 32 by 32, 1,024 cells.

We leave out a screen, a timer, a score and a main program: the tests call one class. Mines chosen at random, difficulty levels, undo and two calls at once come back in Go deeper.

## Step 1: Keep the board as a grid of cells {#grid}

Before Mia clicks anything, something must hold her board. Which cells are mines, which are open, and how many mines there are.

> Think first: Mia's board is 4 by 4 with mines at (0, 1) and (1, 3). What does each cell need to hold, and who holds the cells?

Every rule in this game asks about one thing, the cell. So start there.

| Option | Verdict |
|---|---|
| A set of mine positions, and another set for each later fact | Works at a cost: right for mines, but open, flagged and the number each need a set or a dictionary of their own, all kept in step |
| A grid of numbers, with -1 for a mine | Works at a cost: one number can't also say open or flagged, so a second and third grid follow |
| A grid of Cell objects, each holding its own facts | Our pick |

A Cell holds two yes-or-no facts so far: mine and open. It knows nothing about where it is: the board finds a cell by its place, so the cell needs none. Board holds the size and a grid of cells: a list of rows, each a list of cells, found by row and column.

The constructor makes every cell closed, then marks each mine pair. It skips a pair off the board, and a pair whose cell is a mine already, so each cell holds at most one mine. It also skips a pair that doesn't have exactly two numbers. It counts the mines it marked, and its last line works out every cell's number, which step 2 explains.

{{code: Board.Board}}

One method, contains, says whether a row and a column are on the board. Every later rule asks it before it touches a cell.

{{code: Board.contains}}

Mia's board has 16 cells and mine_count 2. A side board of 3 by 3 shows the skipping.

It is given [[1, 1], [1, 1], [9, 9], [-1, 0], [2, 2], [0]] and keeps two mines, (1, 1) and (2, 2). The repeat, the two pairs off the board and the pair of one number are skipped.

{{figure: cells}}

Rows or columns below 1 make a board with no cells. A board of -2 by 4 holds 0 mines, and contains is always false, so every call on a cell is refused. mine_count, safe_left and flags_left answer 0, and state playing.

Throwing an error on a pair off the board would refuse a board the question says must be made. A MineCell class and a SafeCell class would be two classes for one yes-or-no fact.

One gap: a pair like [0, 'a'] still raises TypeError in the Python reference. The tests never give one.

{{figure: map@grid}}

The cost is one object for each of the 16 cells, though only the mine cells differ at the start. Mia will open (1, 0) first. It should show 1, but nothing yet counts the mines around a cell.

## Step 2: Count each cell's mines once, when the board is made {#counts}

Mia's first click is (1, 0). It must show 1: its one mine, (0, 1), is up and to the right, a diagonal. Nothing yet knows which cells are around (1, 0).

> Think first: (1, 0) must show 1. Which cells are its neighbours, who knows that, and when is the 1 worked out?

Who the neighbours are is one question, so it gets one home. Board.neighbours (the method neighbours of the class Board) lists the cells around a cell, row by row and left to right, and keeps only those on the board.

{{code: Board.neighbours}}

A corner has three neighbours, a cell on an edge five, and a middle cell eight.

The neighbours of (1, 0) are (0, 0), (0, 1), (1, 1), (2, 0) and (2, 1). One holds a mine, so (1, 0) is a 1. (1, 2) has eight neighbours, two of them mines, so it is a 2. The corner (3, 3) has three and no mine, so it is a 0.

{{figure: around}}

Only the four cells up, down, left and right would not do: (1, 0) would show 0 where it must show 1, since its one mine is a diagonal.

Now each cell gets a third fact, its number (the code calls it adjacent). flagged arrives in step 6.

{{code: Cell}}

Next, when to work the number out. Counting on every look would give the same answers, but the counting loop would then sit in opening, in showing a cell and in every later rule.

So the constructor's last act counts once. For each cell, it asks the neighbours and stores how many hold a mine. Python calls this method `_count_adjacent`.

{{code: Board.countAdjacent}}

Mia's numbers come out as 1*21, 112*, 0011 and 0000, row by row, with * for a mine. Working out all 16 looks at 84 neighbours.

{{figure: board-numbers}}

A saved answer like this is a **cache**: a saved copy of a result, kept so it isn't worked out again. It stays right only while the mines it came from stay where they are. So far nothing moves one.

{{figure: map@counts}}

The cost is one more whole number on each cell, and one pass over the board when it is made. Every cell knows its number. But nothing opens a cell, refuses a bad click, or says what Mia sees.

## Step 3: Open one cell, and refuse what can't be opened {#game}

Mia opens (1, 0), then clicks it again, then clicks (4, 0), off the board. The first must open one cell and say 1. The other two must say 0, change nothing and never throw.

> Think first: Mia clicks (1, 0) twice, then (4, 0). What does each click return, and which class decides?

The board answers where things are. What a click is allowed to do is a different question, so it goes in a class of its own.

| Option | Verdict |
|---|---|
| One Minesweeper class holding the grid and every rule | Works at a cost: it passes these calls, but every new rule edits the class that holds the grid |
| Put the rules on Board | Works at a cost: the board then knows about the player too |
| A Board for the grid, a Game for the rules, a thin front (a facade, explained below) for the tests | Our pick |

Game holds the board and the rules. Its reveal checks first, then acts.

1. The cell is on the board: Game calls contains.
2. The cell is not open yet.
3. Only then does it open the cell and return 1.

One trap: Board.cell, which hands back the cell at a row and column, does no bounds check, so Game must call contains first. Game.reveal in full is in step 9.

So reveal(1, 0) gives 1, and cell_at(1, 0) is 1. reveal(1, 0) again gives 0, since it is open.

{{figure: one-click}}

reveal(4, 0) gives 0, and cell_at(4, 0) is the empty string. Every other cell still shows #.

Throwing an error for a cell off the board would break the question's rule. A lock, so only one call runs at a time, isn't needed yet; Go deeper says where one would sit.

cell_at answers as the question says. Its F for a flag arrives in step 6.

{{code: Game.cellAt}}

The tests call Minesweeper, which hands each call to the game and holds no rule. That is a **facade**: one small front that stays the same while the classes behind it change.

{{code: Minesweeper.reveal}}

{{figure: map@game}}

Each call now passes through two more classes. And (3, 0) is a 0: opened alone, it would leave Mia clicking every empty cell around it by hand.

## Step 4: Open an empty region with a stack of cells to visit {#spread}

Mia opens (3, 0), a 0. None of its neighbours can be a mine, or it wouldn't be a 0. So they should open too, and on through every 0 they reach.

> Think first: Mia opens (3, 0), a 0, with (1, 0) already open. Which cells open, in what order, and what does the call return?

The spread gets a class of its own, Flood, which the game hands a cell. It opens the cell and counts it as one cell opened. If the cell is a 0, it goes on the to-visit stack: a pile where the last cell added is the first taken out. A Python list does this at its end, and Java's ArrayDeque with push and pop.

While the stack has cells, take one and look at each neighbour. Skip one that is open already. Open the rest and count each, and a neighbour that is also a 0 goes on the stack. A number opens but adds nothing, so the spread stops at the edge of the region.

{{code: Flood.spread}}

The code has one line for flags that step 6 explains, the `flagged` check in the skip; ignore it for now. Flood never asks whether a cell is a mine. It trusts Game that the first cell is closed and safe, and a neighbour of a 0 is always safe.

Trace Mia's click. (1, 0) is open already. In the figure below, look at the last column: the stack after each take.

1. Open (3, 0). Stack now: (3, 0).
2. Take (3, 0): open (2, 0), (2, 1) and (3, 1), all 0s. Stack now: (2, 0), (2, 1), (3, 1).
3. Take (3, 1): open (2, 2), a 1, and (3, 2), a 0. Stack now: (2, 0), (2, 1), (3, 2).
4. Take (3, 2): open (2, 3), a 1, and (3, 3), a 0. Stack now: (2, 0), (2, 1), (3, 3).
5. Take (3, 3): nothing new. Stack now: (2, 0), (2, 1).
6. Take (2, 1): open (1, 1), a 1, and (1, 2), a 2. Stack now: (2, 0).
7. Take (2, 0): nothing new, since (1, 0) was open. Stack now: empty.

{{figure: spread-run}}

Ten cells opened, so the call returns 10. On a fresh board the same click opens 11.

This is a **flood fill**: start at one cell and spread to every connected cell that passes a test.

| Option | Verdict |
|---|---|
| A spread that calls itself, once for each neighbour of a 0 | Breaks: on Mia's board it opens the same ten cells, but in Python it raises RecursionError on an empty 32 by 32 board |
| Take from the front instead, a queue (first in, first out) | Works at a cost: the same count, opening in widening rings, but taking from the front of a Python list is slow |
| The to-visit stack, taken from the end | Our pick |

A method that calls itself piles up one unfinished call per cell on the call stack, the language's list of calls still running. Python's limit on nested calls (about 1,000) raises an error, RecursionError. A side run on an empty 32 by 32 board, from a plain script, stopped just short of 1,024 cells open, still playing. The to-visit stack lives in memory, so the call stack stays flat.

Two more wrong answers. On a fresh board, a click on (3, 0) with spreading from numbers too opens all 16 cells, both mines included. A version that counts every neighbour it looks at returns 30, because a cell next to three 0s is counted three times.

{{figure: map@spread}}

The stack holds at most the 0s not yet visited, and each cell opened looks at eight neighbours at most. Three safe cells are still closed: (0, 0), (0, 2) and (0, 3). Nothing counts them, so nothing will notice when Mia wins.

## Step 5: Count the safe cells left to know when Mia wins {#end}

After (3, 0), three safe cells are closed. When the last one opens, Mia has won, and nothing records it. And in another game, her first click is (0, 1), a mine: that must end the game at once.

> Think first: Three safe cells are left. How does the game know when Mia has won, and what happens to a click after that?

| Option | Verdict |
|---|---|
| After each click, scan every cell for a closed safe one | Works at a cost: the same answers, but a scan costs every cell on every click, and each path that opens cells must remember it |
| A count of safe cells left, lowered by what each reveal opened | Our pick |

The game keeps one count, which safe_left reports. It starts at the cells minus the mines, 14 on Mia's board, and at 0 the state becomes won. Each reveal lowers safe_left by the number of cells it opened. That only works because step 4's spread counts each cell once.

{{code: Game.safeLeft}}

A mine opened opens that one cell, returns 1, and the state becomes lost. The other mines stay closed. Every call now checks the state first: once it isn't playing, reveal returns 0. These lines sit at the top and the end of Game.reveal, shown whole in step 9.

{{code: Game.state}}

Mia's game goes 14, then 13 after (1, 0), then 3 after (3, 0).

Her other game is shorter. reveal(0, 1) gives 1, and the state is lost. cell_at(1, 3) is still #, and reveal(3, 0) then gives 0.

{{figure: lost-game}}

Opening every mine on a loss would break the rule that the other mines stay closed.

So the game has three states, playing, won and lost. Only a reveal moves the game on, and a finished game never moves again. That is a **state machine**: a fixed set of states and the only moves between them.

{{figure: phases}}

A board with no safe cells is not won from the start. A 2 by 2 board of four mines begins at safe_left 0, playing, until reveal(0, 0) gives 1 and loses.

{{figure: map@end}}

The cost is one counter, right only as long as every opening reports an exact count. Suppose Mia has worked out that (0, 1) holds a mine. She wants to mark it, so one slip can't open it.

## Step 6: Let a flag block opening and stop the spread {#flags}

Mia flags (0, 1). A click on it must now do nothing. And on a fresh board with (2, 1) flagged, a safe 0, a click on (3, 0) must leave it closed and not spread through it.

> Think first: On a fresh board, (2, 1) is flagged, though it is a safe 0. Mia opens (3, 0). Which cells open, and what does the call return?

A cell gains a fourth fact, flagged. flag puts a flag on a closed, unflagged cell while the game is playing, and adds one to the flag count. Otherwise it returns false and changes nothing.

{{code: Game.flag}}

unflag takes one off, with the same refusals. Both refuse every call once the game is over.

{{code: Game.unflag}}

flags_left is the mines minus the flags. It may go below 0, since the player can be wrong.

{{code: Game.flagsLeft}}

Besides flag and unflag, three places read the flag. reveal refuses a flagged cell. cell_at shows F. And the spread skips a flagged cell like an open one, the `flagged` check in Flood.spread, so it never passes through it.

Mia's game: flag(0, 1) is true, flags_left is 1, and reveal(0, 1) gives 0.

On a fresh board, flag(2, 1) comes first. reveal(3, 0) then gives 9, not 11. (2, 1) shows F, (1, 2) stays closed, and safe_left is 5.

{{figure: flag-wall}}

A flagged safe cell must be unflagged and opened before Mia can win. unflag(2, 1) is true, and reveal(2, 1) gives 2. A flagged mine stays flagged after a win.

A spread that opened a flagged cell would give 11 and overrule the player's mark. A flags_left stopped at 0 would hide a wrong flag: three flags on two mines must say -1. Keeping the flags in a set in the game works at a cost: the spread would then need the game's set as well as the board.

{{figure: map@flags}}

The cost is one more fact on each cell and one counter in the game. Suppose the flag at (0, 1) is right. Then (1, 0), a 1, has its one mine found, so (0, 0) is safe, but Mia must still open it by hand.

## Step 7: Open around a number whose flags match it {#chord}

Mia has opened (1, 0) and (3, 0) as before, and flagged (0, 1). (1, 0) shows 1, and its one mine is flagged. She wants one move that opens the rest around (1, 0). And (1, 2) shows 2 with one flag beside it: the same move there must do nothing.

> Think first: Every safe cell is open but (0, 2) and (0, 3). (1, 2) shows 2, and (0, 1) and (1, 3) are flagged. What does chord(1, 2) open, and when does it stop?

chord works only on an open cell with a number above 0, while the game is playing. It counts the flags among the cell's neighbours. If the count equals the number, it opens the neighbours.

| Option | Verdict |
|---|---|
| A loop of its own that opens each neighbour | Works at a cost: a second copy of opening, which must also remember the spread, the count, the loss and the win |
| Call reveal on each neighbour | Our pick |

So chord calls the game's own reveal on each neighbour, in the board's order, row by row and left to right, and adds up what each opened. Calling reveal brings every rule along. A flagged or open neighbour gives 0, a 0 spreads, a mine loses, and the last safe cell wins.

{{code: Game.chord}}

The loop stops once the game is over. That only saves calls, since reveal returns 0 when the game isn't playing.

Mia's chord(1, 0) gives 1: it opens (0, 0). chord(1, 2) gives 0: one flag, number 2. She flags (1, 3), and chord(1, 2) runs again.

It tries (0, 1), flagged, which gives 0. (0, 2), a 2, gives 1. (0, 3), a 1, gives 1, and safe_left reaches 0, so the game is won. The chord stops before (1, 1) and returns 2.

{{figure: chord-scan}}

The flags are taken at their word, never checked against the mines. In a fresh game, Mia opens (3, 0) and flags (0, 2) by mistake. chord(1, 1) sees one flag, matching its 1.

It opens (0, 0), then the mine at (0, 1), and returns 2 with the game lost. (0, 3) stays closed.

{{figure: other-flag}}

Checking each flag against the mines before opening would refuse this chord, and tell Mia her flag is wrong. Opening the neighbours whatever the flags say breaks too. Open around (1, 2) with only one flag down, before (0, 0) is open. It would open (0, 2) and (0, 3), then the unflagged mine at (1, 3), and lose.

{{figure: map@chord}}

Each chord looks at the neighbours twice, once to count the flags and once to open. Every rule is in. Nobody has yet run Mia's whole game through the classes, call by call.

## Step 8: Play Mia's game call by call {#trace}

Each rule has been tried alone. Nobody has checked that they agree when they meet in one game, and an interviewer will ask you to show it.

> Think first: Mia opens (1, 0), then (3, 0). Why does the second call return 10 and not 11?

After each call, say three things aloud: what it returned, safe_left, and the state. Look hardest where code goes wrong: a refused click, the spread, a chord that doesn't match, and the chord that wins.

{{figure: call-table}}

Call 4, reveal(3, 0), gives 10, since (1, 0) is open and the spread skips it. Call 10, the second chord(1, 2), opens two and wins. After that, reveal(3, 3) gives 0, and flag(2, 2) and unflag(0, 1) return false.

Mia sees 1F21, 112F, 0011 and 0000. Her game was kind. In her other game, the very first click hit a mine.

## Step 9: Move the mine away from the first click {#safe-start}

The first click should never hit a mine, when the player turns that rule on. In Mia's other game her first click, (0, 1), lost before she saw a single number.

> Think first: The rule is on, and Mia's first click is the mine at (0, 1). Where does the mine go, and what must happen to the numbers?

The game keeps two more facts. safe_start_on says whether the rule is on: off at the start, and set by safe_start at any time.

{{code: Game.setSafeStart}}

started says whether a reveal has got past the refusals yet. In reveal, after the refusals and before opening, comes one check. If the rule is on, no reveal has got past the refusals, and the cell is a mine, the board moves the mine.

{{code: Game.reveal}}

That is reveal whole, with step 5's state check at the top and its count and win at the end.

First, where the mine goes. Board.move_mine puts it on the first cell, row by row and left to right, that has no mine and isn't the one clicked. Here that is (0, 0); a flagged cell counts too. If there's none, the mine stays and the click loses.

{{code: Board.moveMine}}

Separate MineCell and SafeCell classes would make this move a swap of two objects in the grid. Here it is two fields set.

Moving a mine makes the saved numbers wrong, so we count them again. move_mine's last act works every number out again: *111, 111*, 0011 and 0000. (0, 1), now a 1, opens alone. The call gives 1, mine_count is still 2, and safe_left is 13.

{{figure: moved-mine}}

Throwing saved answers away when what they came from changes is **cache invalidation**. Here the saved answers are step 2's numbers.

The first click is the first reveal that gets past the refusals. started is set after them, so a refused click doesn't use up the rule. Only that click is protected: the next one, reveal(0, 0), gives 1 and loses.

| Option | Verdict |
|---|---|
| Work out every number again after the move | Our pick: at most once a game, 84 neighbour looks on Mia's board, and on a 16 by 30 expert board about a millisecond in Python |
| Work out again only the numbers around the old and the new cell | Works at a cost: less work, but two places to get right, for a move that happens once |

Three wrong answers. Keeping the old numbers breaks. In a side run, no mine was around (0, 1), so its saved number stays 0. The click spreads, opens the moved mine at (0, 0) as if safe, returns 6, and the game goes on.

{{figure: after-move}}

Counting any call as the first breaks too. Mia flags (0, 1), then reveal(0, 1) and reveal(9, 9) both give 0. After unflag(0, 1), the click on (0, 1) is still protected and gives 1; counting the refused calls would lose.

A cell picked at random would break the promise that the same calls give the same answers. And a rule turned on late does nothing: after reveal(3, 0), reveal(0, 1) loses.

{{figure: map@safe-start}}

The rule changed Board, Game and the front. Board gained move_mine, Game two fields, one check in reveal and set_safe_start, and the front safe_start. Flood, Cell, flag, unflag and chord did not change.

The cost is one full pass over the board, at most once a game. This is the final design.

## The final design {#final}

{{figure: map}}

Read it from the top. Minesweeper only passes calls on. Game holds the rules: what a click, a flag and a chord may do, the count of safe cells left, the state, and the first-click rule.

Board holds the grid, knows each cell's neighbours, works every number out, and moves a mine. Flood opens a region. Cell holds four facts and knows nothing about where it is.

Each class trusts its caller for one thing. Flood trusts Game that the cell is closed, unflagged and not a mine. Board.cell does not check bounds, so Game calls contains first.

Here's Mia's winning chord through all of it, call 10.

{{figure: chord-flow}}

A new rule about clicks goes in Game, and may need a field on Cell, as flags did. A new shape of board is an edit of Board.neighbours, as Go deeper shows.

## In the interview {#interview}

Talk the design through, and write the methods that carry a rule. One way to use 50 minutes:

| Minutes | What to cover |
|---|---|
| 5 | Scope: the board, the mines, what is refused |
| 8 | Steps 1 and 2: the grid and its numbers |
| 12 | Steps 3 and 4: one click, and the spread |
| 5 | Step 5: winning and losing |
| 10 | Steps 6 and 7: flags, and opening around a number |
| 4 | Step 8: the game by hand |
| 6 | Step 9: the safe first click, or another change |

Say early that a refused call returns 0 and changes nothing, and that the neighbours live in one method. Write Flood.spread and Game.chord in full, since they carry the most rules.

If time runs short, speak the flags, but keep the spread's stack and the count of safe cells.

What mid, senior and staff each show:

{{levels}}

## Recap {#recap}

We started with an empty grid, and let Mia's game break it.

1. Something had to hold the board: a grid of cells, with bad mine pairs skipped.
2. (1, 0) had to show 1: one method for the neighbours, and every number counted once.
3. A click twice, or off the board: a Game that checks before it acts, behind a thin front.
4. A 0 should open its region: a to-visit stack, taken from the end.
5. Nothing noticed a win: a count of safe cells left, and three states.
6. A mine to mark: flags that block reveal and the spread.
7. A number with its flags all placed: chord, which calls reveal.
8. Show it works: Mia's game, call by call.
9. A first click on a mine: move it, and work every number out again.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

The first four are changes an interviewer may ask for. Name the classes each changes first.

### Difficulty levels, with mines chosen at random {#levels}

"There should be beginner, intermediate and expert boards, with the mines placed at random. How do you add that?"

{{figure: twist-levels}}

A level is a value: rows, columns and a mine count. A new class picks the mine cells with a random generator built from a seed, a starting value that repeats the same choices. A test gives the seed, so it gets the same game twice.

That class hands Board the list of pairs it takes now, so Board and Game don't change. The reference has neither. If mines are chosen after the first click instead, the choosing moves into Game's first reveal.

### Hexagons, or edges that wrap {#shapes}

"A board of hexagons, or a board whose edges wrap around, is wanted. What changes?"

{{figure: twist-shapes}}

Board.neighbours changes, the one method. Hexagons sit in rows shifted half a cell, so which neighbours above and below a cell has depends on whether its row number is odd. Wrapped edges take the row and the column modulo the size, the remainder after dividing by it.

The numbers, Flood and chord stay, since they only ask neighbours. That holds as long as neighbours gives each other cell once. On a wrapped board only one or two cells wide it doesn't. It is an edit, not a new class.

### A flag, a question mark, then nothing {#question-marks}

"A flag should cycle through a flag, a question mark and nothing. Where does that go?"

{{figure: twist-question-marks}}

Cell's flagged field becomes a mark of three values. Every place that reads it decides what a question mark means.

That is six places: flag, unflag, reveal, the spread, chord and cell_at. flag and unflag cycle the mark and count only flags. If a question-marked cell is to be openable, reveal and the spread skip only flags. chord counts only flags, and cell_at shows ?. Board, the numbers and the win stay.

### The best time for each level {#best-times}

"Keep the best time for each level. What do you add?"

{{figure: twist-best-times}}

The reference has no clock. The game is given the time, as an argument on each call or as a clock object a test can set, and keeps the time of the first click. On a win it reports the seconds to a separate Scores class, keyed by level, which keeps the best. The game never reads the scores back.

### Two clicks at once {#two-clicks}

Suppose two clicks arrive on two threads, two lines of work running at the same time. A side run starts after reveal(1, 0) and plays two reveal(3, 0) calls by hand, in this order.

{{figure: race}}

Both pass the check that (3, 0) is closed before either opens it. The first spreads and opens 10. The second spreads from a cell already open, counts it again, and returns 1.

safe_left now says 2, with three safe cells closed. Mia opens (0, 0), then (0, 2), and wins with (0, 3) still shut.

The check and the opening must be one atomic step: one no other call can break into. So take a lock. All the rules sit in one Game, so one lock on the game, taken by every public method, covers it.

chord calls reveal while holding the lock, so the lock must be reentrant: its holder may take it again. Java's synchronized is. Python needs threading.RLock, since a plain Lock would wait for itself for ever.

```java
synchronized int reveal(int row, int col) {
    // the same body as before
}
```

```python
def reveal(self, row, col):
    with self.lock:  # threading.RLock(), made in __init__
        ...  # the same body as before
```

Every other public method of Game takes the same lock. Board, Flood and Cell need none: only Game calls them, and it holds the lock. The tests make one call at a time, so the reference leaves it out.

{{figure: race-two}}

With the lock, the second click waits. Then it finds (3, 0) open, and returns 0.

### In a machine coding round {#coding-round}

In this round you write working code that runs against tests, one file for each class: Cell, Board, Flood, Game and Minesweeper. Python keeps Cell in `board.py`.

{{timeplan}}

Get opening, the spread, the count and the win right first. Then add flags and chord. The safe first click comes last. Keep time for a demo that prints Mia's game call by call.

The reviewer asks why the neighbours live in one place, why the spread keeps a stack, and where a refused click is stopped.

### In an implementation round {#stage-by-stage}

Here the work comes in four parts, each tested before the next.

**Open cells** is steps 1 to 5. These tests catch people: a repeated or off-board mine pair, a click twice, a spread that counts a cell again, and a board of only mines that stays playing.

**Flags** is step 6: a flag the spread must not cross, and flags_left below 0. **Open around a number** is steps 7 and 8: too few flags and a wrong flag. No test runs chord on an open 0 while the game is playing, so check yourself that it does nothing.

**A safe first click** is step 9: a refused first click must not count. No test moves a mine under a flag, so trace that rule yourself.
