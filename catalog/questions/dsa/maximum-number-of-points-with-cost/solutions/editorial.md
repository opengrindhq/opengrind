## Check every column in the row above

The biggest value in a row may be a bad pick. It can leave you far from a bigger value below. So no row can be decided on its own.

Go down the rows, and keep one score for each column: the best total of any path that ends there. After the first row, these scores are just its values.

To pick a cell in the next row, you may come from any column above. A score loses one point for each column it moves. Take the largest one that arrives, and add the cell's own value. A smaller arrival could only end lower, so it is safe to forget it.

The picture below does this for the fourth example. Each step fills one line of the lower grid: what every score above is worth once it reaches that column.

<figure data-figure="every-column"></figure>

After the last row, the largest score is the answer. Building up answers row by row like this is called dynamic programming.

Each cell looks at `n` columns, so the time is O(m n²). With two rows of 50,000 columns, that is 2.5 billion moves, which is too slow. The scores take O(n) space.

## Sweep each row from both sides

Most of that lower grid repeats itself. The picture below shows it again, but looks only at scores that come from the left. Compare the blue numbers with the grey ones above them.

<figure data-figure="one-less"></figure>

One column further costs every one of those scores exactly one point. So the largest stays the largest. We don't need to look at all of them again. Take the result of the column before, subtract 1, and compare it with this column's own score.

That makes one walk across the row, called a sweep. In the picture below, a score is carried to the right and loses one point per column. When a column's own score is larger, that one is carried on instead.

<figure data-figure="left-sweep"></figure>

This walk only sees scores that come from the left. A second one, from the other end, sees those that come from the right.

<figure data-figure="right-sweep"></figure>

Now every column knows the most that can arrive from each side. Take the larger, and add the cell's own value.

<figure data-figure="add-row"></figure>

The new scores then take the place of the old ones, and the next row starts with two new sweeps. After the last row, the largest score is the answer.

### Why nothing is missed

Every column above is to the left, to the right, or straight above. The left sweep covers the first kind, and the right sweep the second. Both include the score straight above, which arrives with no loss.

One sweep is not enough. In the fourth example, a left sweep alone returns 11, because the best path moves left twice. The answer is 15.

The score also has to pay for the move. Adding up the largest value of each row ignores that. On `[[9, 0], [0, 9]]` it gives 18, but the answer is 17.

### Cost

Each row takes two sweeps and one pass of sums, a constant amount of work per cell. So the time is O(m n). We keep a few lists of `n` scores, which is O(n) space.

In C++ and Java, use 64-bit integers. A grid of one column and 100,000 rows, each worth 100,000, reaches 10 billion.
