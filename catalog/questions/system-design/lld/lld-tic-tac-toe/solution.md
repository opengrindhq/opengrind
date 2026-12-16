## The question {#question}

Design a game of Tic Tac Toe for two players on a three by three board. They take turns marking a free cell. After every move the game says whether someone has won, whether it's a draw, or whether play goes on.

We'll follow one game. Nia and Omar play on one phone and pass it back and forth. Nia is X, and starts in the centre.

{{figure: nine-marks}}

Seven marks later, Omar has just taken the middle right. He seems to have missed something: the one cell left finishes Nia's diagonal. She takes it. That ninth mark makes a line, and X wins.

Here's one problem to keep in mind. At Omar's table at home, whoever makes a line *loses*. There, his last move was no slip. It was a trap, because it left Nia only the corner that finishes her own diagonal.

{{figure: two-tables}}

It's the same board and the same line, with the other winner. Which part of our code should know that? Step 8 answers it.

## What we're building {#scope}

Everyone knows this game, so it's tempting to start typing. Ask first. Two of these answers shape the whole design.

| You ask | They say |
|---|---|
| How are the cells numbered, and who moves first? | Row and column from 0 at the top left. X always moves first. |
| What happens to a move that isn't allowed? | It gets false and changes nothing. The same player is still to move. Nothing throws. |
| When does someone win? | The moment their mark completes a row, a column or a diagonal. The game ends there. |
| What if the last mark fills the board and makes a line? | It's a win. A full board is a draw only when there's no line. |
| What do the questions return once the game is over? | Status is the winner's mark, or draw. Turn is the empty string. |
| Will the board stay this size? | No. Later a new game can be up to 10 by 10, with its own line length. |
| Will a line always mean a win? | No. Expect another rule, chosen before a game's first mark. |
| Can two taps arrive at once? | Design for one at a time. Then be ready to say what breaks with two. |

So we build four things.

- Two players take turns, and a move that isn't allowed is refused.
- After every move, the game is won, drawn or still going.
- A new game can start on a bigger board, with its own line length.
- What a line means can be swapped without touching how turns are taken.

And we make two promises. A refused move changes nothing, not even the turn. And one game is judged by one rule, from its first mark to its last.

We leave out drawing the board, names, scores and clocks. A computer player and taking a move back are in Go deeper.

## Step 1: Keep the marks in a grid {#marks}

Nia taps the centre and passes the phone. Omar sees an empty board, because no code remembers her mark.

> Think first: What must the code remember between two taps, and which of those things needs a class?

It has to remember which mark is in which cell. That's one class, Board, and it holds a square grid.

Now look at the other nouns in the prompt: a player, a cell, a move. Each could be a class. But ask what it would do.

| Option | Verdict |
|---|---|
| A list of the moves, in order | Nothing is lost, but "what's in the centre?" means reading through the list, and we ask that on every move |
| A Player class, with one kind for X and one for O | It runs, but the two differ by one letter and do nothing |
| A grid of strings | Our pick |

So a cell is a string: "X", "O", or the empty string when it's free. A player does nothing here but own a mark, so a player is that same string. A move is a row and a column.

{{figure: paper-grid}}

The board can do two things. It puts a mark in a cell, and it says what a cell holds.

{{code: Board.markAt}}

A string could hold any text, such as a small x. But the calls we were given return strings, and only our own code writes the marks. With a free hand in Java, we'd use an enum, a type that allows only the values we list.

And the board writes any mark it's handed, in any order. Nothing says whose go it is.

## Step 2: Let the game hand out the marks {#whose-turn}

Nia taps the centre, then a corner, before she lets go of the phone. The screen sent "X" both times, and the board wrote both. She has two marks and Omar has none.

> Think first: A tap arrives with a row and a column. Who decides whether an X or an O goes there?

The caller, the code that makes the call, shouldn't say which mark to write. So add a class that knows: Game. It holds the board and the **mover**, the mark that goes next.

{{figure: quick-taps}}

Now a tap names only a cell. Game's `play` writes the mover's mark, then passes the turn to the other one. Two X's in a row can't happen, whoever taps.

Could the board keep the turn, since it writes the marks? It would run. But then every change to how turns go would open the class that stores the grid. The board knows marks and cells, and that's enough for one class.

The screen doesn't talk to Game itself. It calls a small class in front, TicTacToe, which passes each call along and decides nothing. So the screen knows one class. If every new game later makes a new Game, the screen still calls `play` and never notices.

{{code: TicTacToe.play}}

In {{fig:quick-taps}}, though, Nia's second tap wrote Omar's O for him, because a tap doesn't say who made it.

On one shared phone, that's for them to sort out. With a phone each, the call would have to name the player.

Game writes wherever it's told. And Omar's first tap is the centre, where Nia's X already is.

## Step 3: Check the move before changing anything {#refuse-first}

Omar's O goes down over her X, and her first move is gone. Then Nia's next tap comes in as row 3, below the board, and the program stops with an error.

> Think first: Omar taps a cell that's taken. What has changed in your game when play returns false?

Nothing may have changed, and the turn is still his.

{{figure: taken-cell}}

Two things make a cell wrong: it's off the board, or it's taken. Game asks the board about both. Off the board comes first, because a cell that isn't there can't be read.

{{code: Board.inside}}

Python has a trap here. Row -1 doesn't fail at all: it quietly reads the bottom row. That's why the check tests both ends.

Only after both checks does `play` write the mark and pass the turn. Here is all of it so far.

```java
boolean play(int row, int col) {
    if (!board.inside(row, col) || !board.markAt(row, col).isEmpty()) {
        return false;
    }
    board.place(row, col, mover);
    mover = other(mover);  // X to O, and O to X
    return true;
}
```

```python
def play(self, row, col):
    if not self.board.inside(row, col) or self.board.mark_at(row, col) != "":
        return False
    self.board.place(row, col, self.mover)
    self.mover = other(self.mover)  # X to O, and O to X
    return True
```

{{figure: order-of-checks}}

Try the other order: write the mark, then take it back if the cell was taken. By then the old mark is gone, and there's nothing to put back. In {{fig:order-of-checks}}, everything left of the dashed line can be refused for free.

Run Omar's taps through it. The centre gives false, and it's still his go. The top middle gives true, his O is there, and the turn is Nia's.

The screen can also ask what a cell holds. That uses the same check, so a cell off the board reads as empty instead of failing.

{{code: Game.cell}}

There's a price. The caller hears false and no reason, so the screen can't tell "taken" from "off the board" unless it looks.

The game now takes nine fair moves. It has no idea that any of them won.

## Step 4: Look only through the new mark {#find-line}

Nia takes the bottom right corner. Her diagonal is there for anyone to see, but `play` says only "true".

> Think first: Nia has just marked the corner. Which lines could be new, and how would you check only those?

We'll end a game at its first line, in the next step. So before this move there was no line, and a new one must contain the new mark.

{{figure: eight-lines}}

| Option | Verdict |
|---|---|
| Type out the eight lines of this board and check each | Right, and easy to read. But the board will grow, and then the list must be written again |
| Scan the whole board after every move | Right on any board, but it reads every cell to find lines that can't have changed |
| Walk out from the new mark | Our pick |

Here's the walk. From the new mark, look in four directions: across, down, and the two diagonals. In each one, walk both ways while the cells hold the same mark. Stop at the other mark, a free cell or the edge.

Add the two sides, and one for the mark itself. That's a **run**: one player's marks side by side in a straight line.

{{figure: walk}}

{{fig:walk}} follows the ninth mark. Across, there's one more X, then an O, so that run is 2. Down and the other diagonal stop at once. Only the diagonal through the centre reaches 3.

Why both ways? Say Nia holds the top left and bottom right corners, and takes the centre last. Walking only down and right, we'd count 2 and miss her line.

{{code: Board.longestRun}}

The walking itself is one short loop. A move costs at most four short walks, each no longer than the board is wide.

{{code: Board.count}}

The board returns the longest of the four runs, and Game compares it with 3. The board only counts. It never says who won.

All this relies on being asked after every move. Handed a board somebody else filled in, it would see only the lines through one cell.

Game can now see that a move made a line. By the next tap, it has forgotten.

## Step 5: Remember that the game is over {#the-result}

Take a quicker game. Nia fills the top row on her third go, with four cells still free. Omar taps a corner anyway. The cell is free, so his O goes down in a game that's already lost.

{{figure: late-tap@tap}}

> Think first: Nia has won, and Omar taps a free cell. What stops him, and how does your game know?

The move that ends a game must leave something behind.

| Option | Verdict |
|---|---|
| Work out the winner each time someone asks | The last mark is forgotten by then, so each question scans the whole board |
| A class for each state a game can be in: Playing, Won, Drawn | It works at a cost: the last two would do nothing but refuse every tap |
| One result, set by the move that ends the game | Our pick |

So Game gets one more field, a value it keeps between calls. This one is `result`, and it starts as "playing".

When the run is long enough, `play` sets it to the winner's mark. And it becomes the first check in `play`: if the result isn't "playing", return false.

{{figure: late-tap}}

Two short methods read it. Status is the result itself.

{{code: Game.status}}

Turn is the mover while the game is playing. After that nobody is to move, so it's the empty string.

{{code: Game.turn}}

The result does repeat what the board already shows. The two agree because only `play` ends a game, and that's the one place to look when a result is wrong.

A result can now be "playing" or a winner. What about a game that nobody wins?

## Step 6: End a full board as a draw {#full-board}

Play the end again, and let Omar see the diagonal. He blocks the corner, and Nia takes the last cell. Nine marks, no line, and the game still says "playing". It's O's turn, with nowhere to go.

{{figure: last-cell@two}}

So `play` needs a second question: is the board full? If it is, and there's no line, that's a draw.

> Think first: The last free cell is marked, and it makes a line. Which two questions does your game ask, and in what order?

In the real game, on the right of {{fig:last-cell}}, the ninth mark did both things at once. It made a line, and it filled the board. Now ask both questions, in each order.

{{figure: last-cell}}

Ask "full?" first, and the game takes the win away from her. So ask about the line first. Only if there is none, ask whether the board is full.

To answer that without reading every cell, the board keeps a count of filled cells. It goes up in `place`, the only method that writes a mark.

{{code: Board.place}}

{{code: Board.isFull}}

Now trace the last three marks: go through them by hand, and write down what the code holds after each. An interviewer will ask for it.

{{figure: trace}}

The eighth mark leaves one cell and no line, so play goes on. The ninth makes a run of 3. X has won, and nobody asks whether the board is full.

{{figure: game-life}}

{{fig:game-life}} is every state a game can be in. Only a new mark can end "playing". Once a game is won or drawn, no tap can change that.

We don't call a draw early, even when nobody can still make a line. We were told a draw is a full board, so ending sooner would refuse moves that are allowed.

The count has a price: it's a second record of what's in the grid. Anything that changes a cell without going through `place` makes it wrong, and that matters in the next step.

The small game is finished. But Nia and Omar are tired of it, and want more room.

## Step 7: Start again on a bigger board {#bigger-board}

Nia asks for a 5 by 5 board where four in a row wins. Ours is always 3 wide, and Game always compares the run with 3.

Those look like one number, and they're two.

> Think first: Nia wants a 5 by 5 board where four in a row wins. What in your code changes, and what doesn't?

Give each number its owner. How wide the grid is belongs to the board, so a board is made with a size.

{{code: Board.Board}}

How long a line must be belongs to the game, so Game holds `line`. The walk doesn't change at all: it already stops at whatever edge it meets.

A bigger board brings one surprise.

{{figure: long-run}}

Nia has two pairs in the top row, with a gap between them. One mark joins them into a run of 5. She needed 4, so she wins. Compare with "at least", never "equal to".

What about the game before this one? It's tempting to keep the board and wipe its cells. For another 3 by 3 game that looks fine. But the count has to go back to nothing too, and that's easy to forget.

{{figure: old-board}}

In {{fig:old-board}}, the quick game left a count of 5 behind. Four marks later the count says 9, and the game calls a draw with five cells free. A new board can't carry anything over. So a new game is a new Board.

{{code: Game.start}}

The numbers are checked before anything is touched. So a refused start leaves the game in progress exactly as it was.

We pay for the size a little: a walk can now be as long as the board is wide. At 10 wide that's nothing. And a new game throws the old one away, so nobody can look back at it.

Any size and any line length work now. Through it all, a line has meant one thing.

## Step 8: Give the meaning of a line its own class {#house-rule}

Back to the problem from the start. They play the same nine marks at Omar's table, where a line loses. Our game says X. It should say O.

> Think first: Same nine marks, same line, the other winner. Which part of your code should know about Omar's rule?

The marks, the turns and the run of 3 are the same at both tables. Only one sentence differs: who has won, now that there's a line?

Today that sentence sits inside `play`. {{fig:homes}} tries three homes for it.

{{figure: homes}}

| Option | Verdict |
|---|---|
| An `if` in `play` | Two lines today, and fine if this is the last rule. Each new one opens the method that takes turns |
| Let the board name the winner | It runs, but the board must learn the rule, and who the other player is |
| A small class for each rule, with one method | Our pick |

The method is `winner`. It's handed the board, the cell just marked, the line length and the other player's mark. It returns the mark that has won, or the empty string if nobody has.

The rule we've had all along becomes StandardRule. A line wins for the player who made it.

{{code: StandardRule.winner}}

Omar's rule is the same question with the other answer. Playing a game to lose is called misere, so the class is MisereRule.

{{code: MisereRule.winner}}

Game holds one rule, and never asks which. In Java the two classes share WinRule, an interface: a type that lists the methods a class must have, and says nothing of how they work. Python needs no such type.

{{figure: ask-the-rule}}

{{fig:ask-the-rule}} is the ninth mark again. Either way, Game stores the answer it gets. This is the finished `play`.

{{code: Game.play}}

Two things stayed in Game on purpose. It knows the turns, so it says who the other player is, and no rule has to work that out. And a full board with no line is a draw at both tables, so the draw isn't a rule's business.

{{figure: twist-misere}}

{{fig:twist-misere}} is your answer when someone asks what changed. This shape has a name worth saying, the **strategy pattern**: one behaviour in a class of its own, so it can be swapped without touching the code that uses it.

The price is two small classes, and an interface in Java, only to decide which mark has won. To read what a line means, you leave `play` and open the rule.

Both rules work. But nothing says how one is chosen, or when it's too late to change it.

## Step 9: Choose the rule before the first mark {#choose-early}

Eight marks are down and one cell is left. It finishes Nia's diagonal, so she's about to win. Omar switches to his rule, and now her only move loses.

{{figure: late-switch}}

> Think first: When may the players switch to the other rule, and how would your game know that it's too late?

A game must be judged by one rule from its first mark to its last. So the rule may change only while the board is empty. The board already counts its marks, which makes that one comparison.

{{code: Board.isEmpty}}

Game finds the rule by its name. For an unknown name, or a board with any mark on it, it returns false and the old rule stays.

{{code: Game.setRule}}

Why not also allow it once a game is over? We were told only an empty board will do, and a finished game still holds its marks. So start a new game first, and then choose.

{{figure: when-allowed}}

Starting a game doesn't touch the rule. One choice lasts for every later game, until somebody changes it.

A player who forgets the rule finds out when they make a line. And if you pick the wrong rule and notice after one mark, you must start again.

That's everything we were asked for. Two taps at the same moment come first in Go deeper.

## The final design {#final}

Here's the whole game. The screen calls TicTacToe, and everything else sits behind it.

{{figure: map}}

Now follow one ordinary move through all of it: Nia's third mark, the fifth of the game.

{{figure: fifth-mark}}

Each question about a mark has one home.

| The question | Its home |
|---|---|
| May it go there? | Game asks, and Board answers |
| Does it make a line? | Board counts the run |
| What does a line mean? | The rule says |
| Is the game over? | Game keeps the result |

So a new size is only two numbers handed to `start`. A new rule about what the last mark did is a new class. It also needs one more name where rules are looked up: `RULES` in rules.py, or `setRule` in Game.java. A rule that changes when a game ends, such as "most lines on a full board wins", would reach Game too.

## In the interview {#interview}

Interviewers pick this question because it's small. They want to see the split, with time left for changes. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope, what to build and what to leave out |
| 8 | Steps 1 to 3: the board, the turn, the checks |
| 12 | Steps 4 to 6: the walk, the result, the draw, and the last three marks by hand |
| 5 | Step 7: a bigger board |
| 8 | Steps 8 and 9: Omar's rule, and when to choose it |
| 7 | One or two changes from Go deeper |

Say early why a player is only a string. Write `play` and the walk in full. The rest can be a name and a line of talk.

Don't draw the rule classes first. Get the small game right, and bring in the second class when the second rule arrives. If you're short of time, speak it: one new class, and `play` asks it.

What each level should show:

{{levels}}

## Recap {#recap}

We followed one mark, and gave each question about it a home.

1. A mark that nobody remembered: a grid of strings.
2. Two X's in a row: a game that hands out the marks.
3. A mark written over another: check first, then change.
4. A line nobody saw: walk both ways from the new mark.
5. A tap after the win: a result that ends the game.
6. A full board still "playing": a draw, asked after the line.
7. More room: a size for the board, a line length for the game.
8. The same line with the other winner: a rule in a class of its own.
9. A rule changed at the last moment: chosen before the first mark.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

These are the follow-ups interviewers reach for. For a change, name the classes that change, and the ones that don't, before any detail.

### Two taps on one cell at the same moment {#same-cell}

On one phone, taps come one at a time. Now put the game on a server, where each tap is a call of its own. Nia double-taps the centre, and both calls run at once.

{{figure: double-tap}}

Both find the cell empty. One call writes X and passes the turn. The other has already passed its checks, so it writes O over the X.

Now one cell is marked, and the count says 2. Play on, and the game can end in a draw with a cell still free.

That's a **race condition**: a result that depends on which of two callers gets there first. The check and the write must happen as one step.

So give each game a lock, something only one call can hold while the others wait. Hold it for the whole of `play`. Java does that with the word `synchronized`, and Python with a `with` block around the lock.

```java
synchronized boolean play(int row, int col) {
    // the checks, the mark, the rule and the turn, as before
}
```

```python
def play(self, row, col):
    with self.lock:  # self.lock = threading.Lock(), set when the game is made
        ...  # the checks, the mark, the rule and the turn, as before
```

{{figure: double-tap-locked}}

Game's other methods take the same lock, even those that only read. Otherwise one could see a mark written and the turn not yet passed. Each game has its own lock, so games never wait for each other.

With several servers, a lock in one server's memory isn't enough. Send every call for one game to the same server. Or keep the game in a database, and save a move only if no other move was saved since you read it.

A lock can't tell who tapped. If the second tap lands on another free cell, it still writes Omar's O. Two phones must send the player with the move.

The code at the end of this page leaves the lock out on purpose. The tests make one call at a time.

### A faster win check, and a huge board {#win-by-counting}

"Can you find a win without walking the board?"

Yes, with two players. Keep one number for each row, each column and the two diagonals. An X adds one to every number its cell belongs to, and an O takes one away. When a number reaches the board's size, on either side of zero, one player holds that whole line.

A move is then at most four small sums, however wide the board is. But a count can't say how long a run is. So each rule changes one call: it asks Board "does this cell complete a line?", not how long the run is.

Taking a move back must undo its sums. And a third player would need a count for each mark.

Try it on Nia's bigger board, where four in a row is enough.

{{figure: line-counts}}

Both rows in {{fig:line-counts}} count 4, and only one has a line. A count can't say whether marks touch, so this works only while a line is as long as the board.

On a 3 by 3 board the walk is just as quick. Say that too.

"And a board a thousand cells wide, where five in a row wins?" Now the counts don't work, but the walk can stop early. Once the run reaches the line length, more marks don't matter. So a move costs as much as a line is long, however wide the board is. The rules must pass the line length to the walk.

The grid is the bigger trouble there: a new game fills in a million empty cells before anyone has played. So keep only the marked ones, in a map, a lookup table from a cell to its mark. A cell that isn't in the map is free. For this, only Board changes.

### Taking back the last move {#take-back}

"Players want to take back the last move, even one that ended the game."

{{figure: twist-undo}}

Game keeps the moves in order. To take one back, it removes the last move, and the board clears that cell and counts one less. The turn goes back to whoever made it.

The result needs no history. Only the last move can end a game, so after taking it back the game is always "playing". With no moves left, the answer is false. And once the board is empty again, the rule may change again.

Both rules stay the same. Expect "and redo?" next: keep the moves taken back in a second list, and empty it when someone makes a new move.

### A side played by the computer {#machine-player}

"One side should be played by the computer. Where does that go?"

{{figure: twist-computer-player}}

Choosing a cell is a new job, so it's a new class. It returns a cell, and never touches the real game.

Board gains `copy`, and Game hands the new class a copy, the line length, its mark and the rule. TicTacToe learns which mark the computer plays, and checks `turn` after each tap. When it's the computer's go, it passes the chosen cell to `play`. So a bad choice is refused like any tap.

How does it choose? For each free cell, it tries its mark on a fresh copy and asks the rule who has won. It takes a cell that wins for itself, and avoids one that hands the game over. Asking the rule matters: at Omar's table, a player that grabs every line plays to lose.

Under the standard rule, it should then block a cell that would win for the other player. To play perfectly, it must follow every possible game to its end, with each side picking its best move. That search, called **minimax**, is quick on the small board. On a bigger one there are far too many games, so it looks only a few moves ahead.

### Marks that fall to the bottom {#falling-marks}

"Marks now drop to the lowest free cell of the column a player picks."

{{figure: twist-falling-marks}}

A move becomes a column. The board learns to name the lowest free row of a column. Game finds that cell before it writes anything, and a full column is refused like a taken cell.

The walk doesn't change, and neither do the rules. They start from the cell where the mark landed, and don't care how it got there.

### A third player {#three-players}

"A third player joins, with a mark of their own."

{{figure: twist-three-players}}

Passing the turn was a flip between two marks. Now it's a list of marks, and Game keeps its place in it. The board never knew how many marks there are, so it stays. So does StandardRule.

Omar's rule needs a decision first. "The other player wins" made sense with two. With three, does the next player win? Or does whoever made the line drop out, and the other two play on?

Ask before you write anything. The second answer changes Game too, since it must skip a player who's out.

### In a machine coding round {#coding-round}

You get about two hours, and the code has to run. The reviewer opens the file tree first, so give each job a file.

- The class the callers use: `solution.py`, or `TicTacToe.java`.
- The turns, the checks and the result: `game.py`, or `Game.java`.
- The grid and the walk: `board.py`, or `Board.java`.
- What a line means: `rules.py`, or `WinRule.java`, `StandardRule.java` and `MisereRule.java`.

{{timeplan}}

Write the rule classes last. Add a small demo that plays the nine marks under each rule, and prints the board after every move. Keep ten minutes for a live change: the reviewer will ask for one.

Then expect these.

- "Where would I add a third rule?" A new class, and one more name in `RULES` in rules.py, or in `setRule` in Game.java. Show that `play` doesn't change.
- "Why is there no Player class?" Ask what it would do, as step 1 does. If players get names or scores, it earns its place.
- "Why doesn't the board say who won?" It would have to learn every rule.
- "How would you test one rule?" Make a board, place three marks, and ask the rule. It needs no Game.

### In an implementation round {#stage-by-stage}

You write working code against tests, in three parts. The code in the steps is the finished version, so leave out what a later part adds until you get there.

**Moves and results** is steps 1 to 6. A move walks at most the width of the board in each direction. These tests catch people:

- a refused move that must keep the turn
- a row or a column below 0
- a last cell that makes a line, and one that doesn't
- a tap after a win, and what turn returns then

**Bigger boards** is step 7. Starting a game fills in a new grid. These tests catch people:

- a diagonal that doesn't touch a corner of the board
- a mark that joins two pairs into a run longer than the line
- a refused start in the middle of a game, which must change nothing

**Another win rule** is steps 8 and 9. Changing the rule is one lookup. These tests catch people:

- a name in capitals, and a name nobody knows
- a change after a win, before a new game starts
- the rule that must still hold in the next game
