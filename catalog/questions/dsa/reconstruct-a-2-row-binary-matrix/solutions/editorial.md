## Settle the full columns first, then place the ones

A column that adds up to 1 can put its 1 in either row. Pick the wrong row, and a later column may have no room.

We could try both rows for every such column. Each one doubles the number of matrices to try, so 30 of them already give about a billion. We need a way to choose once and never go back.

### Left to right gets stuck

The first idea is to fill the columns in order. Keep what each row still needs, and give each 1 to the top row while it needs one. The picture below runs this on the fourth example. Watch the top row's need as the last column comes up.

<figure data-figure="left-to-right"></figure>

The last column adds up to 2, so it needs a 1 in both rows. But the top row's last 1 went to column 3, which could have used the bottom row instead.

### Settle what has no choice

A column's sum tells us how free it is:

- A 2 means both cells are 1.
- A 0 means both cells are 0.
- A 1 means one cell is 1, in either row.

So go through the columns twice. The first pass fills only the columns with a 2, and takes one off both rows' needs each time. The columns with a 1 wait, so they can't take anything a 2 needs.

If a need drops below 0 here, the columns with a 2 alone are too many for that row. No matrix fits, and we can stop.

### Share out the rest

Only the columns with a 1 are left, and they are all alike. Each gives a single 1 to a single row. So it only matters how many go to the top row, not which ones.

The second pass gives them to the top row until it needs no more. The rest go to the bottom row. The picture below runs both passes on the fourth example. Columns with a 1 have an orange sum. Watch them wait until every 2 is settled.

<figure data-figure="settle-then-place"></figure>

The result is `[[1, 1, 0, 0, 0, 1], [0, 1, 0, 1, 1, 1]]`. Taking a safe choice at each column and never going back is called a greedy algorithm.

### Check that both rows end at 0

The sums we are given may not agree. The picture below shows the second pass on the second example, where the rows need more than the columns hold.

<figure data-figure="none-fits"></figure>

It can go wrong the other way too. With `upper = 1`, `lower = 0` and `colsum = [1, 1]`, the bottom row takes a 1 it never needed, and its need ends at −1. So the last check is that both needs are exactly 0. Without it, the code returns a matrix with the wrong row sums.

### Why it is correct

The first pass makes only moves that every valid matrix makes. After it, each column with a 1 meets exactly one unit of need. If those columns are as many as the two needs together, the top row fills up and the rest exactly fill the bottom row. If the numbers differ, no way of sharing them out can work, and a need ends away from 0.

Comparing only the grand totals is not enough. With `upper = 4`, `lower = 1` and `colsum = [2, 2, 1]`, both sides add up to 5. But two columns need a 1 in the bottom row, which may hold only one.

### Cost

Each pass visits every column once and does constant work there, so this is O(n) time for `n` columns. The two rows we return take O(n) space. Beyond them we keep only the two needs.
