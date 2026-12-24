## Try every column above

A cheap cell in one row can block the column that the next row needs. You can't see that from the first row alone.

The picture below shows it going wrong. Each row takes its cheapest cell outside the column just used. Watch what the pick in row 1 costs the rows after it.

<figure data-figure="greedy"></figure>

So a cell can't be judged by its own value. Trying every path would work, but the number of paths is multiplied by `n - 1` at each new row.

Most of that work repeats. The next row only cares which column the path is in now, not how it got there. So for each cell, keep one number: the smallest sum of a path that ends there. It is the cell's value plus the smallest sum in the row above, in any other column.

Step through the picture on the third example. The sum straight above is crossed out each time, even when it is the smallest.

<figure data-figure="every-column"></figure>

Why is one sum per cell enough? Take the best path ending at some cell, and remove that cell. What is left must be the cheapest path to the cell where it now ends. If a cheaper one existed, we could swap it in. This is dynamic programming: each answer is built from smaller answers that are already final.

Each of the `n × n` cells scans a row of `n` sums, so this is O(n³) time. A 200 by 200 grid takes about 8 million checks, which fits the limit. Two rows of sums take O(n) space.

## Keep the two cheapest sums per row

Look at which sum above was added each time. In row 1 of the third example, both cells outside column 0 added the same one: the smallest of the whole row. Only the cell straight below it had to add something else.

That one cell needs a backup, and the backup is the runner-up: the smallest sum in any other column. So the next row needs two sums, and the column of the smallest one.

The picture below uses the fourth example. A sum is blue when it is the smallest or adds the smallest, and orange for the runner-up. Watch two things. Each finished row is cut down to two sums. Then the next row is built from those two alone.

<figure data-figure="two-sums"></figure>

### Why two are enough

A cell can't use the column straight above it, so it can lose at most one of the two sums. The other is still free, and no sum outside these two is smaller. If the two are equal, either one can be called the smallest.

Two mistakes break it:

- **Adding the smallest sum to every cell.** That lets a path go straight down. On `[[1, 9], [1, 9]]` it gives 2, but the answer is 10.
- **Skipping a tie.** The runner-up may equal the smallest sum. It only has to be in another column. Demand a larger value, and `[[1, 1, 5], [0, 9, 9], [9, 9, 9]]` gives 14, but the answer is 10.

### Cost

Each row is scanned a fixed number of times: to build its sums, to find the smallest, and to find the runner-up. So `n` rows of `n` cells take O(n²) time. The code keeps one row of sums, which is O(n) space.
