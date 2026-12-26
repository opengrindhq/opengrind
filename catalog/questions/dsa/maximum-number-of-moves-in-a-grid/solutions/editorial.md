## Try every walk

The hard part is that a good step now can leave you stuck. The biggest value in reach looks like progress, but every later value must be bigger still.

The picture below always takes that biggest value. Watch where the 9 leads.

<figure data-figure="greedy"></figure>

So no value tells you which step is best. The simple fix is to try them all. Start at each cell of the first column, follow every allowed step to the right, and keep the longest walk found.

In the picture, each row of the lower grid lists the cells one start visits. Watch the second row.

<figure data-figure="every-walk"></figure>

This is correct, because no walk is left out. It is also slow. Each cell can lead to three more, so every extra column can multiply the walks by three. With `m` rows and `n` columns that is O(m · 3ⁿ) time. The list of cells still to visit holds at most a few per column, so the space is O(n).

## Work out each cell once

The steps you can make from a cell depend only on that cell. It doesn't matter how you got there. So work out one number for each cell, once: its count, the most steps you can make from it.

- count of a cell = 1 + the largest count among the cells it can step to
- if it can step to none, its count is 0

Every step goes one column right, so a count needs only the counts in the next column. That tells us the order: start with the last column, where every count is 0, and move left.

Step through the picture. When the 2 is worked out, both the 9 and the 3 are bigger. Watch which one it uses, and why.

<figure data-figure="counts"></figure>

No walk is missed. Any walk from a cell is one allowed step, then a walk from the cell it lands on. No walk from there is longer than its count, so 1 + the largest count can't be beaten. The answer is the largest count in the first column, because every walk starts there. This is dynamic programming: each answer is built from smaller answers that are already final.

Five mistakes break it:

- **Forgetting the row above.** On `[[9, 3], [1, 1]]` the only step goes up, from 1 to 3. The answer is 1, not 0.
- **Accepting an equal value.** A grid of 7s has no allowed step, so its answer is 0.
- **Taking the largest count in the whole grid.** On `[[5, 1, 2, 3], [5, 1, 2, 3]]` the 1s have a count of 2, but no walk can reach them. The answer is 0.
- **Reading past the top row.** In Python, row -1 is quietly the last row. On `[[1, 1], [5, 1], [5, 2]]` that lets the top 1 step to the 2 and gives 1. The answer is 0.
- **Changing counts while reading them.** The code reads `after` and writes `best`. With one list for both, the count above already belongs to the new column. On `[[1, 10], [9, 2]]` that gives 2, but the answer is 1.

Each of the m · n cells looks at three cells at most, so this takes O(m · n) time. Only the counts of the next column are kept, so the space is O(m).
