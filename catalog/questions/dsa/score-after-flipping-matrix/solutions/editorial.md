## Try every set of flips

A flip that helps one row can hurt others, because a column flip changes every row at once. So it isn't clear which flip to make first.

The simplest way is to try them all. Flipping the same row or column twice undoes itself, and the order of flips doesn't matter. So each row is either flipped or not, and so is each column. Score the grid for every choice and keep the best.

The picture below runs this on the first example, one set of row flips at a time.

<figure data-figure="every-set"></figure>

It is correct, because every reachable grid is scored. But there are 2^(m + n) sets of flips, and each takes `m × n` steps to score. That is O(2^(m+n) · m · n) time and O(1) space. A 20 by 20 grid has about a trillion sets, which is far too slow.

## Fix the first column, then take each column's majority

Look at one row of four digits. A `1` in its first column is worth 8. The other three columns are worth 4 + 2 + 1 = 7 together. So the first digit beats all the rest combined, whatever they are.

That settles the rows: **a row that starts with `0` always gains from being flipped.** The picture below takes the fourth example row by row. Watch the last row: `0111` is the best a row can be with a `0` in front, and flipping it to `1000` still gains one.

<figure data-figure="rows"></figure>

Now every row starts with `1`, and the row flips are done. Only the later columns are left.

Flipping a column changes no other column, so each one can be decided alone. Every `1` in a column is worth the same, whichever row it is in. So only the number of `1`s matters: flip the column when that gives more of them. With a tie, either choice adds the same.

The picture below does this for the same grid. Each step counts one column both ways and multiplies the bigger count by what a `1` there is worth.

<figure data-figure="columns"></figure>

Settling the most valuable choice first, and never going back on it, is a greedy approach. The code doesn't change the grid. It remembers which rows are flipped and counts as if they were.

### Why nothing better is missed

Take any grid with a row that starts with `0`. Flipping that row raises the score, so that grid wasn't the best one. The best grid therefore has a first column of all `1`s.

There are two ways to get that column: flip the rows that start with `0`, or flip the first column and the rows that start with `1`. The second way leaves every later column exactly opposite to the first way. Since each later column may be flipped anyway, both reach the same best score.

### The traps

Stopping after the row flips is not enough. On `[[1, 0], [1, 0]]` both rows already start with `1`, which scores 4. Flipping the second column gives 6.

Comparing the count with half the rows, rounded down, also fails. On `[[1, 0], [1, 1], [1, 0]]` the second column has one `1` out of three. Half of three rounds down to 1, so that check leaves the column alone and scores 7. Flipping it gives two `1`s and a score of 8. Comparing `as_is` with `m - as_is` avoids any rounding.

### Cost

The row flips look at one digit in each row. The columns look at each cell once, so this is O(m · n) time. One flip mark is kept for each row, so it is O(m) space.
