## Row by row scan

The target can sit in any cell, any number of times. The numbers are in no order. So a cell that holds 3 tells you nothing about the cell beside it, and neither does a cell that holds the target.

That rules out every shortcut. Suppose you skip a cell. It might hold the target, and then your list is one position short. Every cell has to be read at least once.

Reading each cell once is also enough. Go through the rows from top to bottom, and through each row from left to right. When a cell equals the target, add its row and column to a list.

The picture below runs this on the fourth example. Watch the first row: the target is there twice, with another number in between.

<figure data-figure="read-all"></figure>

Two nested loops do the work. The outer loop holds the row number and the inner loop holds the column number. So when a cell matches, its position is already in hand. This order, one whole row and then the next, is called row-major order.

### Why nothing is missed

The two loops reach each pair of row and column exactly once. So each match is added once, never twice. A grid with no match never adds anything, and the empty list is the right answer.

### The near misses

**Leaving the row after a match.** It is tempting to write `break` once a match is found. That is right when you need only one position. Here a row can hold several. The picture below runs that version on the same grid.

<figure data-figure="stop-early"></figure>

It returns two positions out of three. A grid with at most one match in each row, such as the first example, hides this mistake.

**Writing the column first.** In the fourth example, the match in the last row is at `[2, 1]`. Swapped, it becomes `[1, 2]`, a different cell, which holds 6. The row always comes first.

**Using one length for both loops.** The grid need not be square. On `wide-row-many` there is one row and nine columns. An inner loop that stops at the number of rows reads a single cell and finds one match out of five.

### Cost

Each cell is read once, with one comparison. That is O(rows × columns) time, at most 90,000 cells here. No method can do better on unsorted numbers, because each cell must be read.

Beyond the list we return, only the two loop positions and the current value are kept. That is O(1) extra space. The list itself can have an entry for every cell, when the whole grid holds the target.
