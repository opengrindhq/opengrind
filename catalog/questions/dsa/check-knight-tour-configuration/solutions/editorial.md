## Search the board for each next step

The grid tells us the step of every square. We need the opposite: the square of every step. Steps 4 and 5 may be far apart in the grid, and reading row by row doesn't show the knight's route.

So follow the knight. Step 0 must be in the top-left square. Then search the board for step 1, and compare the two squares. The row gap is how many rows apart they are. The column gap is the same for columns. In a knight move, one gap is 1 and the other is 2.

Move to that square, then search for step 2, and so on. The picture below does this on the third example. The grey squares were searched before the next step turned up.

<figure data-figure="search"></figure>

This is correct, but every search starts from the top-left again. Following 8 moves took 44 looks at a board of 9 squares.

### Cost

There are about n² steps, and each search looks at up to n² squares. That is O(n⁴) time. The board is at most 7 by 7, so it still finishes quickly. It keeps only the current square and the next one, so it is O(1) space.

## Place every step, then check each jump

Every search reads the same numbers. So read them once, and write down where each step is. The number on a square says which entry of a table to fill. The entry holds the square's row and column.

The picture below fills the table for the third example. Watch the columns fill out of order.

<figure data-figure="fill"></figure>

Now the steps are in order, and a move is two entries side by side. First check that step 0 is at row 0, column 0. Then work out the two gaps for every pair of neighbours in the table. The first pair that isn't a knight move makes the answer `false`.

<figure data-figure="check"></figure>

If every pair passes, the answer is `true`. That happens in the first example, where all 24 moves are knight moves.

### Why it's correct

The grid holds every step number exactly once. So every square gets one visit, and nothing has to check for a missed or repeated square. What is left is the rule itself: the right start, and a knight move between each step and the next. We check exactly that.

The moves alone are not enough. In the grid below, every move is fine, but the tour starts in the wrong place.

<figure data-figure="wrong-start"></figure>

It is also not enough that the two gaps add up to 3. A straight jump of three squares has gaps of 3 and 0. Ask for a 1 and a 2.

### Cost

Filling the table looks at each of the n² squares once. Checking compares n² - 1 pairs. That is O(n²) time, and the table takes O(n²) space.
