## Check each cell against its row and column

One cell can't tell you whether it is lucky. The answer depends on every other number in its row and in its column.

The simplest way is to go and look. For each cell, read its whole row for the smallest number and its whole column for the largest. If the cell is both, it is lucky.

The picture below does this on the first example. Watch the list on the right as it fills.

<figure data-figure="each-cell"></figure>

It is correct, because it checks the rule word for word. But the list repeats itself. All three cells of a row work out the same smallest number, and all three cells of a column work out the same largest.

There are `mn` cells, and each one reads `m + n` numbers. That is O(mn(m + n)) time and O(1) extra space. At 50 by 50 it is about 250,000 reads, so it passes here. On a much larger grid, the repeated reading would dominate.

## Record row minimums and column maximums, then match

Every cell in a row asks for the same smallest number, so work it out once and keep it. Do the same with the largest number of each column.

First the rows. Each step reads one row and keeps one number beside it.

<figure data-figure="row-numbers"></figure>

Then the columns. Each step keeps the largest number under its column.

<figure data-figure="column-numbers"></figure>

Now go over the cells again. Each cell reads only two numbers, however long its row and column are. Watch for the cell where both turn green.

<figure data-figure="match"></figure>

### Why it is correct

The number beside a row is the smallest in that row, and no number repeats. So a cell equals it only when that cell is the smallest. The number under a column works the same way. Equal to both is exactly the rule for lucky.

### The near misses

- **Checking only the row.** On `row-minimums-trap`, the grid is `[[1, 10], [9, 3]]`. The smallest numbers of the rows are 1 and 3, but 9 and 10 sit in their columns. The answer is an empty list.
- **Checking only the column.** On `column-maximums-trap`, the grid is `[[4, 9], [2, 7]]`. The number 9 is the largest in its column, but 4 is in its row. Only 4 is lucky.

### There is never more than one

Say `x` is lucky. Every other row has a number in `x`'s column, and that number is smaller than `x`. So the smallest number of every other row is below `x` too.

A row has only one smallest number, so a second lucky number would sit in another row. It would be below `x`. But the same argument, started from that number, puts `x` below it. Both can't hold, so there is at most one. The code doesn't need this fact, and it still returns a list.

### Cost

Reading the rows, reading the columns and checking the cells each visit every cell once. That is O(mn) time. We keep one number for each row and one for each column, so the extra space is O(m + n).
