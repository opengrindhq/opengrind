## The question {#question}

Maya plays a falling-blocks game on a board 6 squares wide and 8 tall. Pieces of four squares appear at the top, and she moves, turns and drops each. A piece that can't fall further settles, and a full row disappears.

The board is a grid of squares in rows and columns, counted from 0: row 0 is the top, column 0 the left. A square is written (row, column). A row is shown as text, a character a column: a dot for empty, a settled piece's letter, or a star for the falling piece. `*..... / **....` is two rows, top first.

The pieces come from a seed, a starting number: the same seed always deals the same pieces. Maya's is 1. Here is her board while her fifth piece, an L, falls.

{{figure: game}}

The tests call one class, made as Tetris(width, height, seed). A call is written name(arguments), arguments in the order of the Takes column. '' is the empty string.

| Call | Takes | Answers; when refused |
|---|---|---|
| left, right, rotate | | true if the piece moved or turned; false |
| down | | true if the piece moved down a row; false |
| drop | | how many rows the drop cleared; -1 |
| row | r | row r as text; '' |
| current, next_piece | | the falling piece's letter, the next one's; '' |
| lines, status | | rows cleared so far; playing or over |
| pause, resume (step 10) | | true; false |
| save (step 11), load (step 12) | load takes text | the game as text; load says true or false |

These are Python's names; Java writes nextPiece, rowText and so on. The code shown is the reference, the tested code, in your language.

Keep one problem in mind. When Maya's L lands, rows 5 and 7 are full and row 6 is not. What does the board look like after, and what does drop answer? Step 7 answers it.

The tests come in two stages, groups tested in order: falling, 13 tests, then replay, 13 more. A slip is a wrong version of one rule, written into a copy of the reference. "3 of the 13 falling tests" means three fail with the slip in; 0 means no test sees it.

## What we're building {#scope}

Ask before you draw a class.

| You ask | They say |
|---|---|
| How big is the board? | 4 to 12 wide and 4 to 24 tall. |
| What are the pieces? | The usual seven, I, O, T, S, Z, J and L, each in a square box the spec lists. |
| Where does a new piece appear, and when does the game end? | At the top, its box centred, rounded left. The game ends when a new piece has no room. |
| What can the player do? | Move left or right, turn a quarter clockwise, move down a row, or drop. A move that doesn't fit is refused. |
| How is the next piece chosen? | Fairly, so no shape keeps a player waiting long, and the same from a seed in any language, by a formula in the spec. |
| What do pause, save and load need? | A paused game carries on later. A save is text, and loading it gives back the same game. |
| What happens on a call that can't be met? | Nothing throws (raises an error). It is refused with false, -1 or ''. |
| Threads, a clock? | One call at a time, and no clock. Two at once may come up at the end. |

Two promises sit above the rules. A refused left, right or turn leaves the board and the piece as they were. The same seed and inputs give the same game in either language.

The reference runs no threads (lines of work side by side), so it needs no lock, a guard that lets one call in at a time. It has no clock or disk, and its only randomness is its own generator, started from the seed.

## Step 1: Start with the board {#board}

Maya starts a game 6 wide and 8 tall, and the tests ask for row 1. Nothing holds a square yet.

> Think first: The tests read the board a row at a time, row(r), with row 0 at the top. What does the board hold, and what should row(8) say on Maya's board of 8 rows?

Start with the noun that holds squares.

{{figure: nouns}}

A field is a value each object of a class keeps. A Board has three: width, height, and a grid, a list of rows of characters, all dots at first. A square is a pair of numbers and a row one list, so neither needs a class.

Row 0 is the grid's first list. Maya's board reads `......` on every row. A row that isn't there, such as row(8) or row(-1), answers ''.

| Slip | What happens | Tests that fail |
|---|---|---|
| Count rows from the bottom, so row r reads list height - 1 - r | row(1) shows row 6, which is empty | 12 of the 13 falling tests |
| Throw for a row off the board | row(8) raises an error, though nothing may throw | 1 of the 13 |

A class for each square works at a cost: 288 objects on the largest board, each holding one character.

{{figure: map@board}}

The cost is at most 24 rows of 12 characters. Maya's first piece is an I, and nothing yet says what a piece is.

## Step 2: Keep the seven shapes as data {#shapes}

Maya's first piece is an I, and a T comes next. As seven classes, the shapes would differ only in where four squares sit.

> Think first: The I, O, T, S, Z, J and L each sit in a square box, as the spec lists. What makes one shape different from another, and how many classes does that need?

Here are the seven, each in its box.

{{figure: boxes}}

A shape is data: a letter, its box's size, and its four squares in the box. The I's box is 4 wide, the O's 2, the rest 3. One class, Shape, holds a shape, and a map, a lookup from a key to a value, holds the seven by letter. Java writes it as a method, Shape.of, and Python as a dictionary, SHAPES; here is part of each.

```java
static Shape of(char letter) {
    return switch (letter) {
        case 'I' -> new Shape('I', 4, new int[][] {{1, 0}, {1, 1}, {1, 2}, {1, 3}});
        case 'O' -> new Shape('O', 2, new int[][] {{0, 0}, {0, 1}, {1, 0}, {1, 1}});
        case 'T' -> new Shape('T', 3, new int[][] {{0, 1}, {1, 0}, {1, 1}, {1, 2}});
        // S, Z and J the same way
        default -> new Shape('L', 3, new int[][] {{0, 2}, {1, 0}, {1, 1}, {1, 2}});
    };
}
```

```python
SHAPES = {
    "I": Shape("I", 4, [(1, 0), (1, 1), (1, 2), (1, 3)]),
    "O": Shape("O", 2, [(0, 0), (0, 1), (1, 0), (1, 1)]),
    "T": Shape("T", 3, [(0, 1), (1, 0), (1, 1), (1, 2)]),
    ...
    "L": Shape("L", 3, [(0, 2), (1, 0), (1, 1), (1, 2)]),
}
```

A new shape is one more line.

| Option | Verdict |
|---|---|
| A class for each shape | Works at a cost: seven classes that differ only in four pairs of numbers |
| A list of names, with a switch wherever a shape matters | Works at a cost: a new shape edits every switch |
| One Shape class, and a map by letter | Our pick |

{{figure: map@shapes}}

A mistyped square shows only when that shape falls. Nothing yet says where the I's box goes.

## Step 3: Keep the falling piece apart from the board {#piece}

Maya's I appears, and row(1) must read `.****.`. Written into the grid, the I must be rubbed out before every move, and looks like settled squares.

> Think first: Maya's board is 6 wide, and her I has just appeared in its box 4 wide. Where is the falling piece kept, and which squares of row 1 does it cover?

The falling piece is a Piece: its shape, its turn (0 until step 5), and the row and column of its box's top left corner. In Java it is a record, a class whose fields are set once, in its constructor. It lists its squares by adding that corner to the shape's.

{{code: Piece.cells}}

Game.spawn starts a new piece's box on row 0, its left column at (width - box size) / 2, rounded down; step 9 shows it whole.

The board holds only what has settled. Reading a row copies it and draws a star on each square of the falling piece.

{{code: Board.rowText}}

Maya's I has a box 4 wide, so its left column is (6 - 4) / 2 = 1, and its squares sit on row 1, columns 1 to 4.

{{figure: spawn}}

So current() is I, row(1) is `.****.`, and next_piece() says T.

| Slip | What happens | Tests that fail |
|---|---|---|
| Round the centre up | every shape in a box 3 wide starts a column to the right | 7 of the 13 falling tests |
| Put the piece's top square on row 0, not its box's top | Maya's I is on row 0, so row(1) reads empty | 5 of the 13 |

Game holds the board and the falling piece. Tetris, the class the tests call, is a **facade**: one thin class in front that passes each call on and decides no rule itself.

{{code: Tetris.row}}

{{figure: map@piece}}

The cost is a class that only passes calls on. Maya presses left twice, and the second time the I is against the wall.

## Step 4: Try the move before you keep it {#moves}

Maya presses left, and the I goes to column 0. She presses left again. Move first and check after, and the piece stands in column -1 until something moves it back.

> Think first: Maya's I is on row 1, columns 0 to 3, against the left wall, and nothing has settled. She presses left. How does the game find out the move is refused, and what has changed?

Don't change the piece to try a move. Moving makes a new Piece and leaves the old one alone.

{{code: Piece.moved}}

The game asks the board whether the new piece fits. If so, it becomes the falling piece; if not, it is thrown away, and left says false.

{{code: Game.place}}

A Piece is an **immutable value**: an object that is never changed once made, so a change makes a new one. A refused move changed nothing, so it needs no undo.

One method, Board.fits, decides what fits for every input. Nothing has settled yet, so for now it asks only that each square is on the board. Here is a sketch of left; right uses +1, and step 11 adds a line.

```java
boolean left() {
    return place(piece.moved(0, -1));
}
```

```python
def left(self):
    return self.place(self.piece.moved(0, -1))
```

The figure tries Maya's two lefts.

{{figure: try}}

Her first left fits: true, and row(1) is `****..`. Her second has a square in column -1: false, and row(1) stays `****..`.

| Slip | What happens | Tests that fail |
|---|---|---|
| Move the piece, then check | the I stays half off the board, and a later settle writes outside the grid | 11 of the 13 falling tests |

Moving, checking and moving back works at a cost: every kind of input needs its own way back, and one forgotten leaves a piece in a wall.

{{figure: map@moves}}

The cost is a new piece of four squares on every input: a few bytes a key press. The T comes next, and Maya turns it.

## Step 5: Turn with one rule inside the box {#turns}

Maya turns the T a quarter clockwise. Seven shapes with four turns each is 28 drawings to type, and one wrong square is a bug only one shape shows.

> Think first: The T sits in a box 3 wide, with squares at (0, 1), (1, 0), (1, 1) and (1, 2). Where does each go after a quarter turn clockwise, without drawing it?

One rule turns every shape. In a box of size n, a quarter turn clockwise moves the square at row r, column c to row c, column n - 1 - r. The box stays put.

{{figure: quarter}}

So the T's (0, 1) goes to (1, 2). Each Shape works out its four turns once, in its constructor.

{{code: Shape}}

A Piece's turn picks one of the four. Turning makes a new piece, like a move.

{{code: Piece.turned}}

rotate is left with turned in place of moved. A turn that doesn't fit is refused; nothing tries the piece a column over.

Maya's T turns: true. Two lefts: true, true, so its squares are in columns 0 and 1. She turns again, and the next turn has a square in column -1.

{{figure: wall}}

So rotate says false, and rows 0 to 2 still read `*..... / **.... / *.....`.

| Slip | What happens | Tests that fail |
|---|---|---|
| Turn the other way: row c becomes n - 1 - c | the turned T sits a column further left, so Maya's second left is refused | 4 of the 13 falling tests |
| After turning, slide the squares to the box's top left corner | the same: her second left is refused | 4 of the 13 |
| If the turn doesn't fit, try it one column over | Maya's second turn says true, though nothing may try a shifted place | 0 of the 13 |

The last slip passes every test.

{{figure: map@turns}}

The cost is four lists of four squares a shape, made once. Maya drops the T, and a J follows. Nothing yet says when a piece stops falling.

## Step 6: Settle the piece that can't fall {#land}

Maya's T drops onto her I, and a J lands. She lowers the O a row at a time; the fifth time, the J is under it. If down only says false, the O hangs there for ever.

> Think first: Maya's O is on rows 4 and 5, columns 2 and 3. Row 6 reads `T.JJJ.`, so the squares under the O are taken. She presses down. What happens, and what does down answer?

Now there are settled squares, so fits also asks that every square of the new piece is empty.

{{code: Board.fits}}

down tries the piece a row lower. If that doesn't fit, the piece settles where it is, and down says false. drop moves it down until the next row doesn't fit, then settles it. Settling writes the piece's letter into its squares; the Piece is gone.

{{code: Board.settle}}

Game.lock settles and brings the next piece (step 7 shows it); where pieces come from is a few steps on.

Maya's T drops: 0, and rows 4 to 6 read `T..... / TT.... / T.....`. The J drops: rows 6 and 7 read `T.JJJ. / IIIIJ.`.

{{figure: lower}}

The O's down says true four times, then false. Rows 4 and 5 read `T.OO.. / TTOO..`, and current() is L.

| Slip | What happens | Tests that fail |
|---|---|---|
| down only moves; a piece settles on drop | the O is still falling after down says false | 1 of the 13 falling tests |
| fits checks the edges only | Maya's T sinks a row into the I, and its letter overwrites the I's first square | 3 of the 13 |

{{figure: map@land}}

drop tries a row at a time, at most 24 tries. Maya sends the L down the right wall, and it fills two rows but not the one between.

## Step 7: Clear full rows in one pass {#clear-rows}

Maya's L lands, and rows 5 and 7 are full, but not row 6. Note the full rows, 5 and 7, and remove row 5: old row 7 is now row 6, and the noted 7 points past it.

> Think first: After the L settles, rows 4 to 7 read `T.OO.. / TTOOLL / T.JJJL / IIIIJL`. Rows 5 and 7 are full. How do you remove both, and what do rows 6 and 7 read after?

Don't move rows one at a time. Build a new grid: keep every row that still has a dot, in order, and put an empty row on top for each row removed. drop answers the count.

{{code: Board.clearFullRows}}

Here is Maya's board before and after.

{{figure: apart}}

Rows 0 to 4 and row 6 are kept, and two empty rows go on top. Rows 6 and 7 now read `T.OO.. / T.JJJL`, and drop says 2.

lock goes in order: settle, clear, count, then the next piece, so cleared rows make room for it. The count goes into cleared, a counter (a number that only goes up), which lines() reports.

{{code: Game.lock}}

lines() is 2. The S appears, and next_piece() says Z.

| Slip | What happens | Tests that fail |
|---|---|---|
| Clear only the lowest full row | row 5 stays full, and drop says 1 | 1 of the 13 falling tests |
| Put the new empty rows at the bottom | the kept rows float up, and Maya's rows 6 and 7 read empty | 1 of the 13 |
| List the full rows' numbers, remove each by number, then add empty rows on top | after row 5 goes, row 7 is past the grid, and Python throws on Maya's L | 1 of the 13 |
| Walk up from the bottom: remove a full row, add an empty one on top, move up a row | Maya's rows come out right; of two full rows next to each other, the upper is skipped | 0 of the 13 |

The last slip passes every test. So do drop answering lines() so far, and bringing the next piece before the clear; Practice catches each.

{{figure: map@clear-rows}}

The cost is one pass of at most 24 rows a settle. So far: I, T, J, O, L, S, and Z next. Nothing says why.

## Step 8: Deal the shapes from a seeded bag {#bag}

Maya's game must feel fair, and her seed must deal the same pieces on any device. Pick each shape at random, and the I can stay away for twenty pieces; use a language's own random numbers, and Python and Java differ.

> Think first: The spec's random(n) sets state to (state times 1103515245, plus 12345) mod 2147483648, starting from the seed, and returns state mod n. How do you deal fairly, the same from the same seed?

Deal in bags. A bag holds all seven shapes once, shuffled; when it is empty, shuffle another. So at most twelve pieces come between two of the same shape.

The numbers come from a **pseudo-random generator**: a formula that turns one number into the next, so a run looks random but repeats from its seed. SeededRandom keeps one number, its state.

{{code: SeededRandom}}

Only whole numbers are used, never floating point (numbers with a fraction, which can round differently). Java's state is a long: an int overflows and can go negative under %.

The shuffle starts from I O T S Z J L and walks from place 6 down to place 1, swapping each with a place chosen at or before it. Here is seed 1's first bag.

| Place i | random(i + 1) | Swap | The bag after |
|---|---|---|---|
| 6 | 4 | L with Z | I O T S L J Z |
| 5 | 3 | J with S | I O T J L S Z |
| 4 | 4 | none | I O T J L S Z |
| 3 | 1 | J with O | I J T O L S Z |
| 2 | 1 | T with J | I T J O L S Z |
| 1 | 1 | none | I T J O L S Z |

PieceBag keeps a queue of letters, taken from the front, and shuffles a new bag when it runs out.

{{code: PieceBag}}

{{figure: bags}}

While the Z, the seventh, falls, next_piece() asks the bag to peek. It is empty, so it shuffles the second bag, I Z L J O S T, and says I.

{{code: Game.nextPiece}}

| Slip | What happens | Tests that fail |
|---|---|---|
| Pick each shape with Python's own seeded generator | the first piece is an S, not an I | 13 of the 13 falling tests |
| Shuffle from the front, or swap each place with any of the seven | another order from the same seed | 13 of the 13, and 11 |
| Start a new generator from the seed for each bag | every bag is the first again, so after the second I comes T, not Z | 1 of the 13 |
| next_piece says '' until the bag is refilled | while the Z falls, next_piece says '', not I | 0 of the 13 |

{{figure: map@bag}}

The cost is one number and at most seven letters. A shape can still come twice in a row, across two bags. The Z lands, then the I, and the next Z has no room.

## Step 9: End when a new piece has no room {#game-over}

Maya's I can't fall, since the Z is right below, so its drop settles it on row 1. The next Z would cover two of its squares, with row 0 still empty.

> Think first: The I has settled on row 1, columns 1 to 4. The next Z's squares would be (0, 1), (0, 2), (1, 2) and (1, 3). Is the game over, and what do current(), drop() and lines() say?

The end is decided where a piece appears. spawn places the next shape at the top and asks whether it fits. If not, there is no falling piece, and the state becomes over.

{{code: Game.spawn}}

The state is one field, a word: playing or over. Every input checks for playing before it moves; step 11 shows where.

{{figure: no-room}}

The Z's drop says 0, and the I's says 0 and ends the game: status() is over, current() and next_piece() say '', left() false, drop() -1.

{{code: Game.current}}

Rows 0 to 2 still read `...... / .IIII. / .ZZ...`, and lines() is 2.

| Slip | What happens | Tests that fail |
|---|---|---|
| Show the Z that didn't fit | current says Z | 1 of the 13 falling tests |
| The drop that ends the game says -1 | -1 means no piece could be dropped; this one was, and cleared nothing | 1 of the 13 |
| Over when a settled square reaches row 0 | Maya's row 0 is empty when the Z has no room, so her game goes on | 0 of the 13 |

{{figure: map@game-over}}

The last Z was taken from the bag and never shown. That ends the falling stage.

## Step 10: Add paused as a third state {#pause}

A flashback: before the end, as the Z appeared, Maya paused. Her left and her drop must do nothing until she comes back, and the board must still show.

> Think first: Maya's Z has just appeared, and status() is playing. She calls pause(), then left() and drop(), then row(0). What does each say, and from which states can she pause?

The state gains a third word. pause moves playing to paused, resume moves it back, and each says false from any other state.

{{code: Game.pause}}

{{code: Game.resume}}

Every input already asks for playing, so paused inputs are refused with no new code. Queries don't ask, so they answer.

{{figure: life}}

States with the moves allowed between them make a **state machine**: a fixed set of states, and the moves allowed from each one to another.

Maya's pause says true, and status() is paused. left() says false, drop() -1, and row(0) still shows the Z, `.**...`. resume() says true.

| Option | Verdict |
|---|---|
| Two yes-or-no fields, paused and over | Works at a cost: both true means nothing, and every method must guard against it |
| One state: playing, paused or over | Our pick |

| Slip | What happens | Tests that fail |
|---|---|---|
| Let pause work from any state | an ended game can be paused, and its status says paused | 1 of the 26 tests of both stages |
| While paused, current says '' | the queries must still answer | 0 of the 26 |

{{figure: map@pause}}

The cost is one more word. Maya wants to finish later on another device, but the game lives only in this object.

## Step 11: Save the inputs, not the board {#log-save}

Still back at the paused Z, Maya resumes and saves. Save the board, and the next pieces are lost: they hang on the bag and the generator. A board shows where the game stands, not how it got there.

> Think first: Maya's game came from a board 6 by 8, seed 1, and her inputs; some were refused, two came while paused. What must a save hold to play back exactly, and which inputs go in?

Everything follows from the size, seed and inputs, so save those, a letter an input: L left, R right, C rotate, D down, H drop.

Every input first calls accept. If the game is being played, accept writes the letter into the log before the move is tried, so a refused move is written too. A paused input, or one after the end, is refused unwritten.

{{code: Game.accept}}

Here is left whole; right and rotate are the same shape.

{{code: Game.left}}

down and drop are whole now too.

{{code: Game.down}}

{{code: Game.drop}}

A Recording holds the width, height, seed and letters, and writes them as width, space, height, space, seed, a colon, then the letters. In Java it is a record.

{{code: Recording.text}}

{{code: Tetris.save}}

Keeping each input so it can be run again is the **command pattern**: each request kept as a small object or code that can be stored and run again later. Here a command is one letter.

{{figure: letters}}

Maya's save says `6 8 1:LLHCLLCHCCRHDDDDDCCCRRRHH`, 25 letters. Her refused second left and turn are there; the paused left and drop are not.

| Slip | What happens | Tests that fail |
|---|---|---|
| Write only the inputs that moved something | her text loses its refused L and C | 2 of the 26 tests of both stages |
| Write inputs made while paused too | her text gains L and H | 1 of the 26 |
| Save the generator's state now in place of the seed | the text says `6 8 836760821`, and a load deals from a later point | 10 of the 26 |

{{figure: map@log-save}}

The cost is a letter an input, for the whole game. After the end, her save has two more H's, 27 letters. She loads it on her other device, and nothing reads it yet.

## Step 12: Load by playing the inputs again {#load}

Maya loads her saved text. A load that sets the board straight from text needs its own copy of every rule, and the first change makes it and play disagree.

> Think first: Maya's game is over. She calls load(`6 8 1:LLX`), then load(`6 8 1:LLHCLLCHCCRHDDDDDCCCRRRHHHH`). What does each say, and what is the game afterwards?

Loading is playing. parse reads the text: unless it is width, height, seed, a colon and letters, one to ten digits a number, each in range, it gives back nothing (null or None).

{{code: Recording.parse}}

Otherwise, replay makes a new Game from the size and the seed, and presses each letter.

{{code: Recording.replay}}

press calls the methods a player calls: L calls left, H drop. Python uses a map, Java a switch.

{{code: Game.press}}

The new game takes the old one's place only once it is built.

{{code: Tetris.load}}

A game that depends only on its start and its inputs is **deterministic**: it always gives the same result from the same start and the same inputs.

{{figure: replay}}

load(`6 8 1:LLX`) says false, since X is no input, and the ended game stays. The 27 letters load: true, status() over, lines() 2, row(1) `.IIII.`, row(7) `T.JJJL`, and save gives the same text. A new game is never paused, and letters after the end are refused, so not logged again.

| Slip | What happens | Tests that fail |
|---|---|---|
| Put the new game in place before checking the numbers | a bad text has already replaced the game | 1 of the 26 tests of both stages |
| Forgive a space at either end, or a minus sign | text that must be refused loads | 1 of the 26 |
| Keep the loaded letters as the new log | letters after the end come back in the next save | 1 of the 26 |

{{figure: map@load}}

A load costs as much as the game did. Maya says her T wouldn't turn by the wall, and calls it a bug.

## Step 13: Reproduce a bug from a saved game {#reproduce}

Maya reports a bug: her T wouldn't turn by the wall. It happened once, on her device.

> Think first: You have Maya's saved text, `6 8 1:LLHCLLCHCCRHDDDDDCCCRRRHHHH`. Her complaint is about her second turn of the T, the seventh letter. How do you see that moment on your own machine?

Load her text, cut just before the moment. Nothing reads a clock or a shared source of random numbers, so it plays out the same on any device. Three lines make a test.

```java
Tetris game = new Tetris(6, 8, 1);
game.load("6 8 1:LLHCLL");
game.rotate();
```

```python
game = Tetris(6, 8, 1)
game.load("6 8 1:LLHCLL")
game.rotate()
```

load(`6 8 1:LLHCLL`) says true. current() is T, and rows 0 to 2 read `*..... / **.... / *.....`.

{{figure: cut}}

rotate() says false, and save() says `6 8 1:LLHCLLC`. It isn't a bug: the turned T would cross the wall, and the rules say no nudge. Each letter more shows the next moment.

The cost is that a text replays only under its own rules: change one, and old saves play another game. This is the final design.

## The final design {#final}

{{figure: map}}

Read the class diagram from the top. Tetris passes every call to Game, and load swaps in a new one. Game holds the rules, log, state and lines. Board says what fits, settles and clears. Piece never changes, Shape holds four turns, PieceBag deals from SeededRandom, and Recording turns a game into text and back.

A sequence diagram puts each class in a column and each call as an arrow, in order from the top. Here is Maya's drop of the L.

{{figure: one-drop}}

And here is her load.

{{figure: one-load}}

Everything lives in memory: a game survives a restart only if its saved text does.

## In the interview {#interview}

Write the methods that carry a rule: fits, place, turned, clearFullRows, lock and refill. Here's one way to use 50 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the board, the calls, what is refused |
| 8 | Steps 1 to 3: the board, the shapes, the falling piece |
| 10 | Steps 4 to 6: moves, turns and landing |
| 7 | Steps 7 and 8: clearing rows and the bag |
| 5 | Step 9: the end |
| 10 | Steps 10 to 12: pause, save and load |
| 5 | Step 13, or another change |

Say early that a move is tried on a new piece, and that a save holds inputs. Trace Maya's L and her save aloud.

What each level should show:

{{levels}}

## Recap {#recap}

1. Row 1: a Board of rows, row 0 on top.
2. An I and a T: one Shape class and a map.
3. The I appeared: a Piece apart from the board, behind a thin Tetris.
4. A left into the wall: a new piece, kept only if it fits.
5. A turn: one rule inside the box.
6. The O couldn't fall: down and drop settle it.
7. Rows 5 and 7: keep rows with a dot, empty rows on top.
8. Fair and repeatable: bags from a seeded generator.
9. No room for the Z: the end is decided where a piece appears.
10. The phone: a third state.
11. A save: the size, the seed and every input taken.
12. A load: play the letters again.
13. A bug report: load the text, cut before the moment.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

For each change, name first the classes that change and those that don't. Each was tried on a copy of the reference.

### Pieces that fall by themselves {#gravity}

{{figure: twist-gravity}}

Pieces now fall on their own, faster with more lines. Time comes in as an input, tick(), letter G, logged like the rest; a timer outside calls it. Every few ticks it does what down does: in our copy, the larger of 1 and 3 - lines / 2, so 3 at first and 2 after Maya's two lines. All 26 tests pass, and a save of six ticks loads back.

### A turn that nudges off the wall {#wall-kicks}

{{figure: twist-wall-kicks}}

A turn at a wall should nudge rather than fail. rotate tries the turned piece at a short list of nudges and keeps the first that fits: in our copy 0, +1 and -1 columns, the I also +2 and -2, from a map by letter. Maya's T now turns, and 1 of the 13 falling tests fails, since its rule changed.

Her old text now plays another game, over with 0 lines. So put a rules version in the save.

### Points for rows cleared {#scoring}

{{figure: twist-scoring}}

Rows cleared together should score more. lock already knows how many rows a settle cleared. Our copy adds 0, 100, 300, 500 or 800, and Tetris gains score(). Maya's two rows at once score 300, and a load gives 300 again: the score is worked out from the game, so the save doesn't change. All 26 tests pass.

### Keeping one piece back {#hold}

{{figure: twist-hold}}

A player may set the piece aside once a piece. The game keeps one held shape and a yes-or-no field, reset when a piece settles. hold() is an input with letter A, since the tests use X as a letter no input has. Maya holds her I and the T falls; a second hold is refused but logged. After a drop, hold brings the I back, and `6 8 1:AAHA` loads the same.

### Keys and a timer at the same moment {#two-callers}

With gravity, a timer's thread calls down while Maya's key calls left on another thread.

{{figure: race}}

Both calls read the same piece, each keeps its own new one, and the later write wins: the fall is lost.

Put one lock in Tetris, since load swaps the game, and take it in every method, reads included: synchronized in Java, a threading.Lock in Python. A second call waits for it. One queue of inputs played by a single thread also works, and gives the log one order.

{{figure: lock}}

### What each call costs {#costs}

A move or turn checks four squares. drop tries at most 24 rows, then clears in one pass of at most 288 squares. load replays every input; a checkpoint of the board, bag and generator would shorten a long game's load.

The statement asks for controls that respond at once, but no test times a call: we claim only small, fixed work a call.

### In a machine coding round {#coding-round}

You write working code that runs, a file for each class: Tetris, Game, Board, Piece, Shape, PieceBag with SeededRandom, and Recording.

{{timeplan}}

Build the board and a moving piece first, then turns, landing, clearing and the bag; pause and save last. The reviewer asks where the fit check is, how to add a shape, and why the save holds inputs.

### In an implementation round {#stage-by-stage}

**Falling** is steps 1 to 9: a turn into the wall, rows apart, the I in its box and the second bag catch people. **Replay** is steps 10 to 13: a refused input logged, paused ones not, and bad text.

No test catches a one-column nudge, two full rows next to each other, drop answering lines so far, or a blank query while paused. The parse reads one to ten digits, so `6 8 00000000001:` is refused. A negative seed deals in Python, throws in Java, and its save won't load.
