## The question {#question}

Design the game 2048 for one player. A square grid holds tiles, and each tile is a power of two.

A move slides every tile as far as it goes in one direction. Two equal tiles that meet merge into one, worth their sum. After a move that changed something, a new tile appears. The game is won when a tile reaches the target, and lost when nothing can move.

{{figure: start}}

We'll follow one player, Priya. Her grid is four by four, and she's aiming for a 2048 tile.

Her top row reads 2, an empty cell, 2, 4. Her third row reads an empty cell, then 2, 2, 2. The other two rows are empty.

Here's the problem to keep in mind. Take her top row alone and slide it left. The two 2s meet and make a 4, which now sits right beside the other 4. Is the row 4 4 with two empty cells, or a single 8?

{{figure: top-row}}

Her third row has three equal tiles. Which two merge, and does that change when she slides right? Step 3 answers the first question, and step 4 the second.

## What we're building {#scope}

Ask before you draw a class. These answers decide most of the design.

| You ask | They say |
|---|---|
| How big is the grid, and how are its cells numbered? | Square, four by four to begin with. Any size from 2 to 8 is allowed, and any other size means 4. Rows and columns count from 0, row 0 at the top. |
| What can a tile be, and how do tiles get onto the grid? | A power of two from 2 to 65536. The caller puts one on a cell, and 0 clears it. Any other value is refused and changes nothing. |
| When three or four equal tiles meet, which ones merge? | Pairs form from the edge the tiles slide toward, and each tile merges at most once a move. 2 2 2 2 gives 4 4, and 2 2 2 gives 4 2. |
| What does a move return, and what if nothing moves? | The points: the sum of the tiles made by merges. If no cell changed, -1, and nothing else happens. A word that isn't left, right, up or down gives -1 too. |
| Where does the new tile go? Is it random? | Nothing is random. The caller gives a number, called the pick, and a value, 2 or 4. Count the empty cells after the slide, row by row, and take the remainder when the pick is divided by the count. |
| When is the game won, and when is it lost? | The caller gives a target when the game is made, and any target below 4 means 2048. Won when a tile reaches the target, even on a grid that can't move, and play may go on. Lost when the grid is full and no two neighbours can merge. |
| Will the rules change? | Expect other merge rules and other grid shapes later. Design so they're easy to add. |
| Can two calls arrive at once? | Design for one call at a time. Then be ready to say what breaks with two. |

So we build five things.

- A square grid of tiles, where any cell can be set or read.
- A slide that merges every tile toward one edge, in any of four directions.
- After a move that changed the grid, one new tile where the caller says, and the score.
- An answer to whether the game is won, lost or still being played.
- A merge rule that can be swapped without touching the code that slides.

Two promises sit above the rest. A bad value, direction or pick changes nothing, and a bad size or target is replaced. None of them throws, or raises an error. And the same calls always give the same grid, so every test has one right answer.

We leave out drawing the grid and reading keys or swipes. There's one player, and nothing is saved: the game lives in memory.

## Step 1: Hold the grid as numbers {#grid}

Priya's grid has a 2, an empty cell, a 2 and a 4 on its top row, and no code holds it. Nothing can put a tile on a cell or read one back.

> Think first: Of all the nouns in the prompt, which ones need a class, and what is a tile?

The prompt is full of nouns: game, board, grid, tile, cell, row, column, move. Give a class only to one that has something to do.

{{figure: nouns}}

A tile is the first one people try. Say a Tile object keeps its value, its row and its column, and the game keeps a list of them. Now slide Priya's top row left. Her 4 started in column 3 and ends in column 1.

{{figure: tile-objects}}

The grid knows where the 4 went. The Tile still says column 3, unless every slide remembers to fix it, as {{fig:tile-objects}} shows. Two places now say where a tile is, and after a slide one of them can be wrong.

And a Tile does nothing that a number in a cell doesn't. So a tile is a number, and where it sits is the cell that holds it. An empty cell holds 0. Row, column and cell are only ways to find a place in the grid.

So the design starts as one class, Board. It holds its size and a size by size grid of whole numbers, its cells. `set` puts a value on a cell, and trusts its caller to name a cell on the grid. Step 6 adds the class that checks. A small helper, `in_range` (`inRange` in Java), says whether a row and a column are on the grid.

{{figure: map@grid}}

Reading is where a caller can go wrong, so reading never fails. A cell off the grid reads as 0.

{{code: Board.get}}

A row comes back as a list from left to right. A row off the grid comes back as an empty list.

{{code: Board.row}}

It costs one small array for the whole game. And no tile can say which earlier tile it came from. Nothing we were asked for needs that.

Now Priya swipes left. Every row must slide, and so far nothing knows how even one row slides.

## Step 2: Slide one row on its own {#one-line}

Priya swipes left, and her top row, 2 . 2 4, must close its gap. A slide of the whole grid needs a loop for each row and each column, before you know how one row slides.

> Think first: Before thinking about the grid, what does a move do to one row of four numbers?

A move on the grid is the same job done to each row, or to each column. So write that job once, for a plain list of numbers. Slide it toward its front, the list's first place.

{{figure: squeeze}}

Keep the tiles that aren't 0, in their order, and fill the rest with 0. Here's her top row, a place at a time.

| Place | Value | The new row so far |
|---|---|---|
| 0 | 2 | 2 |
| 1 | empty | 2, the gap skipped |
| 2 | 2 | 2 2 |
| 3 | 4 | 2 2 4 |

One 0 then fills the end, and the row is 2 2 4 and an empty cell.

The part that does this is LineSlider. It takes a list and returns a new one. It knows nothing of the grid, the rows or the direction, and it changes nothing it's given.

That makes its slide a **pure function**: a function whose answer depends only on what it's given, and that changes nothing else. So you can test it with four numbers and no board.

{{figure: map@one-line}}

You could move each tile one cell at a time, and repeat until nothing moves. It ends in the same row. But it loops up to three times a row, and the next rule, that a tile merges only once, is then hard to keep.

The cost is a new short list for each line on every move. That's four numbers each, on Priya's grid.

But look at the row it gives: 2 2 4. The two 2s sit side by side, and they should have merged. Sliding is only half of a move.

## Step 3: Merge each tile at most once {#merge-once}

Priya's top row after the slide reads 2 2 4 and an empty cell. Merge equal neighbours until none are left, and the 2s make a 4, which then merges with the 4 into an 8. But the rules say 4 4.

{{figure: merge-twice}}

> Think first: In 2 2 4 ., the 2s make a 4 beside a 4. How does the code stop that fresh 4 from merging again?

Two rules hide here. A tile made by a merge must not merge again in the same move. And of three equal tiles, the pair nearest the edge merges. Both come out of one walk along the line.

Walk the line once, from the front, and build the new line as you go. Skip each 0.

A tile merges with the last one placed only if they're equal and that last one wasn't just made by a merge. Otherwise it's placed after it. So remember one thing as you go: whether the last tile placed is **fresh**, made by a merge in this move.

{{figure: walk}}

{{fig:walk}} follows Priya's top row, 2 . 2 4. Place the 2, and skip the empty cell. The next 2 equals it, and it isn't fresh, so they make a 4, worth 4 points, marked fresh.

The 4 then meets a fresh 4, so it's placed after it. The row is 4 4 . ., worth 4.

Walking from the front makes the pair nearest the edge merge first. Her third row, . 2 2 2, gives 4 2 . . and 4 points. Walk it from the back and the far pair merges instead, giving 2 4 . ., which is wrong.

The points are the values of the tiles a merge made. So the slider returns the new line and the points together, in a small class called SlideResult.

{{code: SlideResult}}

The code is in step 7, once the merge rule exists.

{{figure: map@merge-once}}

The cost is one fresh flag carried along the walk. Forget it, or reset it in the wrong place, and the 8 comes back.

Left works now. But Priya could have swiped right, up or down, and a copy of this walk for each would read the row from the wrong end.

## Step 4: Read every direction as a line {#four-ways}

Priya swipes right, and her third row, . 2 2 2, must become . . 2 4, since the pair nearest the right edge merges. A copy of the left walk, still reading from the left, gives . . 4 2.

> Think first: How can one slider that only slides toward the front serve all four directions?

| Option | Verdict |
|---|---|
| Four loops, one for each direction | Works at a cost: the walk is written four times, and one copy that reads from the wrong end merges the wrong pair |
| Turn the grid so the direction becomes left, slide left, turn it back | Works at a cost: two copies of the grid a move, and a different number of turns for each direction to get right |
| A direction that says which cell is at each place of a line | Our pick |

Every direction slides tiles toward an edge. So read each line with that edge first. Then every slide is the same slide toward the front, and the slider never changes.

A Direction does the reading. Given a line's number and a place along it, it says which cell that is. Place 0 is always at the edge the tiles slide toward.

{{figure: read-order@left}}

Left reads a row from the left, and right reads it from the right. Up reads a column from the top, and down from the bottom.

{{figure: read-order}}

{{code: Direction.at}}

The board reads each line through the direction, hands it to the slider, and writes the answer back through the same direction. Try right on Priya's third row.

Read from the right edge, it's 2 2 2 and an empty cell. The slider gives 4 2 and two empty cells. Written back from the right edge, the row is . . 2 4.

Up is the same on a column. Her first column, read from the top, is a 2 and three empty cells, and that 2 is already at the front.

{{figure: map@four-ways}}

The cost is a small sum to find each cell on every read and write. Direction holds one short rule for each way.

Priya slides left twice more. The last time, nothing moves, and the board can't say so.

## Step 5: Say when nothing moved {#changed}

Priya slides left three times. The first slide gives 8 points and the second gives 8. The third changes nothing, and it answers 0 until the board looks for a change.

But a row . . . 2 that slides to 2 . . . and scores nothing answers 0 too. Only one of them was a move.

> Think first: Two slides both gain no points. One moved a tile, one didn't. How does the board know which?

| Option | Verdict |
|---|---|
| It moved if it scored points | Breaks: . . . 2 slides to 2 . . . and scores 0, yet it moved |
| Copy the grid, slide, and compare the two | Works at a cost: a whole copy for every move, to learn what the write already saw |
| Note a change as each cell is written back | Our pick |

Tell the two apart where the change happens. As the board writes each line back, it compares every cell with what was there. If any differs, the grid moved. If none does, the slide answers -1, and that includes an empty grid.

Points of 0 now mean that tiles moved but none merged.

{{figure: three-slides}}

| Slide | Points | Did a cell change? | It answers |
|---|---|---|---|
| First left | 8 | yes | 8 |
| Second left | 8 | yes | 8 |
| Third left | 0 | no | -1 |

After the second slide, her top row is a lone 8 and her third row is 4 2. Nothing in either can slide left.

You could check first whether any line could move, then slide. That's right too, but the check is a second slider that must agree with the first. The write-back already knows.

The changed flag is a line or two in the board's slide, and step 7 shows that method whole.

{{figure: map@changed}}

The cost is one true or false carried through the slide. And -1 now shares a number line with points, so a caller who adds it to a score without checking takes a point off. Here -1 is the question's contract. In your own design, a small result that holds the points and whether anything moved is cleaner.

The board also takes whatever it's given. A value of 3, a direction called sideways and a grid of size 1 all get in.

## Step 6: Give the grid an owner that checks {#owner}

A caller puts a 3 on row 0, asks for a slide called sideways, and opens a game of size 1. The board stores the 3, nothing turns the word into a Direction, and a 1 by 1 grid can never move.

> Think first: A caller asks for a slide called sideways. Who should notice, and what comes back?

If the board checked, the grid of numbers would know the game's rules, and every new rule would edit the class that slides. And throwing an error is out, since we were told that nothing throws.

So add the class that knows the game's rules, Game. It owns the board, and it checks every request before the board sees it.

{{figure: checks}}

A size from 2 to 8 is kept, and any other means 4. A value goes on a cell only if the cell is on the grid and the value is 0 or a power of two from 2 to 65536.

A word becomes a Direction only if it's left, right, up or down. Any other word gives -1 and changes nothing.

{{code: Direction.parse}}

Game has two calls that slide. Its slide only moves the tiles, and its move, in step 8, also adds a new tile. The tests use slide to check the sliding alone.

Game's slide calls parse first, and stops with -1 if it gets nothing back. Step 8 shows that method.

The board stays a grid of numbers that trusts its caller. One more class stands in front, Game2048, the class the tests call. It only passes each call to the game, so tests have one plain entry point and Game can change behind it. Its move, score and status calls are filled in at steps 8 and 9.

{{figure: map@owner}}

Every call now passes through two more classes. And the board trusts whoever calls it: handed a 3 directly, it would store it. So every call must come through Game.

Game now knows what a tile may be, and the slider knows when two tiles merge: two facts about the same numbers, in two classes.

## Step 7: Give the merge rule one home {#rule}

The interviewer asks where the merge rule lives, and says other rules will come. Today it lives in two places. Game decides that 3 isn't a tile, and the slider decides that two equal tiles make their sum.

> Think first: Where does the code decide that two tiles merge, and what must change for a different rule?

| Option | Verdict |
|---|---|
| Keep the equal test and the sum inside the slider | Works at a cost: fine for one rule, but a second means editing the loop that slides, and Game's value check with it |
| A rule name, and an if in the slider for each | Works at a cost: every new rule is another branch in the slider and in Game, and the two lists of rules drift |
| One small part that the slider and Game both ask | Our pick |

Put the facts about tiles in one small part, the merge rule. It answers three questions: may this value be a tile, do these two tiles merge, and what do they become?

{{figure: rule-home}}

Game holds the rule and asks it whether a value is a tile. The slider asks it about each pair it meets. The slider and the board never name a rule, so a new rule doesn't edit them.

So all three hold it as a MergeRule. That's an **interface**: a type that names the methods a class must have, and says nothing of how they work. MergeRule's three methods are isTile, merges and result.

Today's rule is Doubling: powers of two from 2 to 65536, equal tiles merge, and they become their sum. Python needs no interface. Any object with is_tile, merges and result will do.

Game picks the rule in one line when it's made, the one place a new rule is wired in. Game2048's constructor is fixed, so that line sits inside Game. Your own design could pass the rule in.

{{code: Doubling}}

Here's the walk from step 3, now asking the rule about each pair. The fresh flag is `lastIsFresh` (`last_is_fresh` in Python).

{{code: LineSlider.slide}}

Game hands the rule to the board on each slide, and the board hands it to the slider. Here's the board's whole slide, with step 5's changed flag.

{{code: Board.slide}}

Setting a tile now asks the rule whether the value may be a tile.

{{code: Game.setTile}}

The rule's tile check limits what a caller may set, not what a merge may make. Two 65536 tiles still merge into 131072, and nothing breaks.

And the values a new tile may have, 2 or 4, stay a check in Game's move, which step 8 adds. The rule isn't asked about them.

{{figure: map@rule}}

Giving each tile a method that merges it with another fails too. Tiles become objects again, the drift from step 1 comes back, and the rule is spread over every tile.

It costs one more class, and an interface with a single class behind it until a second rule arrives.

A slide now works and checks what it's given. But Priya's move still adds no tile, and nothing keeps her score.

## Step 8: Add a tile after a real move {#new-tile}

Priya moves left, and a new 2 should appear where the caller says, with a pick of 5. Nothing adds a tile after a slide yet, and nothing keeps her score.

> Think first: Priya moves left with pick 5. When do you count the empty cells, and which cell gets the tile?

A move is a slide, then a new tile, then points. The order inside it is where people slip.

1. Game checks everything first: the word, a pick of 0 or more, and a value of 2 or 4. A bad one changes nothing, not even the slide.
2. It slides. If the slide says -1, the move stops there with -1: no tile and no points.
3. The points go on the score.
4. The board places the tile.

{{code: Game.move}}

Check before sliding. Slide first and then refuse a value of 8, and the move answers -1 on a grid that has already slid.

The board places the tile by counting the empty cells after the slide, in reading order: row by row from the top, and left to right in each. It takes the one numbered pick **modulo** the count: the remainder when the pick is divided by the count.

{{figure: empty-cells}}

Priya moves left with pick 5 and value 2. The slide gives 8 points and leaves 12 empty cells. Numbered from 0 in reading order, cell 5 is row 1, column 3, and the 2 goes there. The move answers 8, and the score is 8.

A pick of 17 lands on the same cell, since 17 modulo 12 is 5. So any pick of 0 or more lands somewhere.

{{code: Board.place}}

Count before the slide, and you get a different cell. Before it, Priya's grid has 10 empty cells, and number 5 is row 2, column 0. The slide fills that cell with a 4.

{{figure: count-first}}

The score grows by the points of every slide or move that changed the grid, and by nothing else. So add the points, never the answer: a refused move answers -1 and would take a point off. Game's slide adds to the score the same way.

{{code: Game.slide}}

{{figure: map@new-tile}}

Each new tile means walking the grid to count its empty cells. That's sixteen at most on Priya's grid.

The grid fills, and tiles grow. Nothing says when Priya has won, or when she can't move.

## Step 9: Work out won or lost when asked {#status}

Here's a full grid: 2 4 2 4, then 4 2 4 2, then 2 4 2 4, then 4 2 4 8. No slide can change it, and nothing says the game is over. Another grid has a tile at the target, and nothing says the game is won.

{{figure: stuck@full}}

> Think first: The grid is full. How do you know whether a move is left, without making one?

| Option | Verdict |
|---|---|
| Look only for an empty cell | Breaks: a full grid with an 8 above an 8 can still move up, and would be called lost |
| Try all four slides on a copy of the grid | Works at a cost: four copies and four slides each time someone asks |
| Look for an empty cell, then each cell's right and lower neighbour | Our pick |

Don't store the status. Read it from the grid each time it's asked. A stored field would go wrong the first time a caller sets a tile without a move.

Won comes first. If any tile is at least the target, the game is won, even when it can't move. A target below 4 means 2048. The best tile, the largest value on the grid, answers it, and it's 0 on an empty grid.

Then lost. No cell is empty, and no two neighbours would merge. The board looks at each cell's right neighbour and the one below it, so every pair is seen once. That's enough because Doubling doesn't care which tile comes first. A rule where order matters would need both orders asked.

It asks the merge rule whether they merge, not whether they're equal. So a new rule needs no new check.

{{code: Board.hasMove}}

{{figure: stuck}}

The full grid above is lost. Put an 8 in place of the 4 above that last 8, and the only pair that merges is one above the other. The game is still being played, and a check of each row alone would miss it. Put 2048 in that last corner instead, and the grid is stuck but won.

{{code: Game.status}}

If lost were checked first, a full, stuck grid that holds 2048 would be called lost.

{{figure: map@status}}

It costs a walk over the grid each time the status is asked. In return, there's nothing to keep in step and nothing to go stale.

Each part has been checked on its own. Nobody has played a whole game through them.

## Step 10: Play a small game by hand {#trace}

An interviewer will say "show me it works". Say the grid after each call, aloud. A trace is a test you can run with a pen.

> Think first: The grid is 4 2 on top and a lone 2 below. Priya moves left. What comes back, and what changes?

Priya plays a 2 by 2 game with a target of 8. It starts with a 2 in the top left and a 2 in the bottom right. After each move, say four things: what it answered, the grid, the score and the status. Each move names its direction, its pick and its value.

{{figure: trace}}

1. Left, pick 0, value 2: answers 0, since tiles moved but none merged. The grid is 2 2 on top and a lone 2 below.
2. Up, 0, 2: answers 4, since the left column merges. The grid is 4 2 on top and 2 below, and the score is 4.
3. Left, 0, 2: nothing can slide left, so it answers -1 and adds no tile.
4. Right, 0, 2: answers 0. The bottom 2 slides right, and the new 2 fills the cell it left: 4 2 over 2 2.
5. Up, pick 1, value 4: answers 4. One empty cell is left, so pick 1 lands on it. The grid is 4 4 over 2 4, and the score is 8.
6. Left, 0, 2: answers 8. The grid is 8 2 over 2 4, the score is 16, and the game is won.
7. Up, 0, 2: nothing can move, so it answers -1, and the game is still won.

Slow down at three places. Move 3 changes nothing, so it adds no tile. Move 5's pick is larger than the count, so it wraps. And after move 6 the grid is full and stuck, but won is checked first.

## The final design {#final}

Here's the whole design.

{{figure: map}}

Read it from the left. Callers talk to Game2048, which passes every call on. Game owns the board, the rule, the target and the score, and checks every call.

Board holds the numbers. It reads its lines through a Direction and hands each one to the LineSlider, which asks the MergeRule about each pair.

Here's Priya's move left, with pick 5 and value 2, through all of it.

{{figure: move-flow}}

Each class has its own reason to change. A new way of merging is a new class beside Doubling, and Game's one line that picks it. A new shape of grid edits Board and Direction, and a new check on what comes in edits Game. The slider changes for none of them.

## In the interview {#interview}

Talk the design through, and write only the methods that carry a rule. Here's one way to use 45 minutes.

| Minutes | What to cover |
|---|---|
| 5 | Scope: the grid, what a move answers, where a new tile goes |
| 8 | Steps 1 and 2: the grid, and one row slid on its own |
| 8 | Steps 3 and 4: merging once, and four directions |
| 6 | Steps 5 and 6: a slide that moved, and the game that checks |
| 5 | Step 7: the merge rule |
| 6 | Step 8: the new tile and the score |
| 4 | Step 9: won or lost |
| 3 | Step 10: the small game by hand |

Say early why there's no Tile class. Write the slider's walk and the move in full, since people get those two wrong. The rest can be a name and a line of talk.

If time runs short, speak the merge rule's class instead of writing it. But keep the trace, which is worth more than another class.

Then expect a push or two. The usual ones are another merge rule, a grid that isn't square, undo, new tiles by chance, and walls. Go deeper answers each.

What each level should show:

{{levels}}

## Recap {#recap}

We started with a grid of numbers, and let each thing Priya did break it.

1. A grid that no code held: a board of whole numbers.
2. A row to slide: one job for a plain list, toward its front.
3. A fresh 4 that merged again: one walk from the front, with one fresh flag.
4. A slide to the right: a direction that reads each line from its edge.
5. A slide that changed nothing: a change noted as each cell is written back.
6. A 3, a word called sideways and a size of 1: a game that checks.
7. The merge rule in two places: one rule that both ask.
8. A new tile and a score: check, slide, score, then place, counting after the slide.
9. Won or lost: read from the grid when asked, won first.
10. A whole game: traced by hand.

Check yourself:

{{check-yourself}}

## Go deeper {#go-deeper}

The first five are changes an interviewer may ask for. For each, name the classes that change and the ones that don't, before any detail.

### Tiles that merge by another rule {#other-rule}

"Tiles now merge when they're neighbours in the Fibonacci sequence, not when they're equal. What changes?"

{{figure: twist-other-merge-rule}}

A tile is now a Fibonacci number, where each number is the sum of the two before it: 1, 2, 3, 5, 8 and on. Two tiles merge when they're neighbours in the sequence, 1 and 1 too, and they become their sum. So 2 and 3 make 5.

That's a new class beside Doubling, with the same three methods, and Game's one line now picks it in place of Doubling. The slider doesn't change, since it already asks the rule about each pair. Neither does the board, whose lost check already asks the rule, nor Direction.

One check doesn't move by itself, though. Game's move still refuses any new tile that isn't 2 or 4, and the rule isn't asked about that. A Fibonacci game starts its tiles at 1 or 2, so that check must change too.

The cleaner fix gives the rule a fourth question, which values a new tile may have, and lets Game ask it. Say plainly that "one new class" isn't the whole change.

### A grid that isn't square {#other-shape}

"The grid should be able to have a different number of rows and columns. What changes?"

{{figure: twist-rectangular-grid}}

Board keeps rows and columns, not one size. Direction takes both: a row has as many places as there are columns, and a column as many as there are rows. So how many lines a slide walks, and how long each is, depends on the direction.

Game checks both sizes, and Game2048's constructor takes both. The slider never knew the shape, so it stays as it is. So do the rule and the reading order for a new tile.

### Taking back the last move {#undo}

"Players want to undo their last move. What do you keep?"

{{figure: twist-undo}}

Before each move or slide, Game keeps a copy of the cells and the score. If the answer is -1, it drops the copy, so a refused move or slide leaves nothing to undo. Board learns to copy and restore its cells, and Game2048 gets an undo call.

Then ask two things. How many moves back? One is a single copy, and more is a list of copies with a limit.

And what does a set_tile do to them? The simplest answer is to clear them, since the grid changed under them. The slider, the rule and Direction stay the same.

### New tiles by chance {#chance}

"Now new tiles appear by chance, a 2 nine times in ten. How do you add that, and still test it?"

{{figure: twist-real-randomness}}

Game is handed a source of choices: an interface with one method. A move with no pick asks it for the pick and for the value. The real source draws random numbers, and a test hands in one with fixed answers.

Board's place still takes a pick, so every test so far still runs. Don't draw a random number inside Board or Game, or no test can say where a tile will land.

### Cells that tiles can't enter {#walls}

"Some cells are walls. Tiles can't enter them. What changes?"

{{figure: twist-blocked-cells}}

Board marks the walls. It splits each line into runs between walls, and slides each run on its own, so a tile stops at a wall as it would at an edge. Counting empty cells, placing a tile and the lost check all skip walls, and set_tile on a wall is refused.

The slider stays as it is: it still slides one list, which is now a run. So do the rule and Direction.

### Two calls on one game at once {#two-calls}

Say the game sits behind a screen that redraws while Priya plays. The screen reads every row while a move is half done.

{{figure: two-calls}}

{{fig:two-calls}} shows it on Priya's first move left. The board has written her top row, 4 4 . ., but not yet her third row, which still reads . 2 2 2. The score isn't added yet either. So the screen draws a grid that never existed.

That's two callers running at once. The fix is one lock on Game: something only one caller can hold, while the others wait. Every public method takes it, the reads too: tile, row_values, score, status and best_tile. Without it on the reads, the screen still sees half a move.

The board, the slider and the rule need no lock of their own, since they're reached only through Game. Game's move doesn't call its own slide, and no public method calls another. So one plain lock never waits on itself.

In Java, `synchronized` takes the game's own lock. In Python, the game makes one when it's built.

```java
synchronized int move(String direction, int pick, int value) {
    Direction d = Direction.parse(direction);
    if (d == null || pick < 0 || (value != 2 && value != 4)) {
        return -1;
    }
    int gain = board.slide(d, rule);
    if (gain < 0) {
        return -1;
    }
    total += gain;
    board.place(pick, value);
    return gain;
}

synchronized List<Integer> rowValues(int row) {
    return board.row(row);
}
```

```python
def move(self, direction, pick, value):
    with self.lock:  # threading.Lock(), made in __init__
        parsed = Direction.parse(direction)
        if parsed is None or pick < 0 or value not in (2, 4):
            return -1
        gain = self.board.slide(parsed, self.rule)
        if gain < 0:
            return -1
        self.total += gain
        self.board.place(pick, value)
        return gain

def row_values(self, row):
    with self.lock:
        return self.board.row(row)
```

The rest of Game's public methods take the lock the same way. The reference has no lock, since its tests make one call at a time.

### In a machine coding round {#coding-round}

A machine coding round asks for working code, not a drawing. You have about two hours. Use one file for each job, named after the job. The reviewer opens the file tree before any code.

- The class the callers use: `solution.py`, or `Game2048.java`.
- The checks, the score and the status: `game.py`, or `Game.java`.
- The grid, its lines and its empty cells: `board.py`, or `Board.java`.
- One line slid and merged: `sliding.py`, or `LineSlider.java` and `SlideResult.java`.
- The four ways to read a line: `directions.py`, or `Direction.java`.
- The merge rule: `rules.py`, or `MergeRule.java` and `Doubling.java`.

{{timeplan}}

Get one row sliding and merging right before any grid. A slider that's right on 2 2 2 2 and . 2 2 2 beats four directions that merge the wrong pair. Then add the directions, then the move and the status.

Keep time for a demo that prints the small game from step 10, move by move, and for a live change. The reviewer runs the demo first.

Then expect these.

- "Why is there no Tile class?" Show what a tile object would have to keep in step, as step 1 does.
- "Where does the merge rule live?" Open Doubling, from step 7.
- "How does right reuse left?" Show the direction's `at`, from step 4.
- "Add another merge rule." It's a new class beside Doubling, and the slider isn't edited. Then say what else changes, as Go deeper does.
- "Why is Direction not an enum?" In Java it can be, with the same `at`. Each way's rule still sits in one place.
- "What if a rule cares which tile comes first?" The lost check then asks both orders, as step 9 says.

### In an implementation round {#stage-by-stage}

An implementation round hands you the work in parts, and runs tests after each. Here there are three parts, and each adds to the last without rewriting it. Read the code in the steps as the finished version, and leave out what a later part adds until you get there.

**Slide and merge** is steps 1 to 7. A slide walks each line once. These tests catch people:

- three equal tiles in a line, and four
- a merged tile that would merge again
- a slide that changes nothing, and one that moves tiles but scores 0
- a size out of range, a bad word, and a value that isn't a tile

**Moves, new tiles and score** is step 8. A move adds one walk to count the empty cells. These tests catch people:

- a pick counted before the slide
- a pick larger than the count, which wraps
- a refused value, which must not slide the grid
- a refused move, which must not take a point off the score

**Won or lost** is step 9. A status is one walk over the grid. These tests catch people:

- won on a full, stuck grid
- a full grid whose only pair is one above the other
- a target below 4
