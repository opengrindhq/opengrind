## Try every path

The hard part is that the richest next cell isn't always on the best path. A rich cell can lead to empty ones, and a step only sees one column ahead.

The picture below shows it going wrong. The path starts at the richest cell of the first column and always steps to the richest cell in reach. Watch where the second step leaves it.

<figure data-figure="greedy"></figure>

So no step is safe to pick by its own gold. The simple fix is to try them all. From a cell, ask each cell it can step to for the most gold from there to the last column. Add this cell's gold to the largest answer. A cell in the last column answers with its own gold.

Step through the picture, which uses a small mine of two rows. Each tree holds every path from one starting cell. Watch the blue and orange cells: both are worked out in each tree, and their answers never change.

<figure data-figure="every-path"></figure>

This is correct, because every path is one route down one of the trees. It is also slow. Each new column can multiply the number of paths by three, so 100 columns give far too many.

That is up to O(3ᴹ) time for each of the `N` starting cells. The recursion goes one call deep per column, so it takes O(M) space.

## Best total to each cell

The trees repeat work because they ask about the same cells again. So work out one number for each cell, once: the most gold on any path from the first column to that cell.

A path comes into a cell from the column before, from the row above, the same row or the row below. At the top or bottom edge, one of those is missing. Whichever way the path came, it adds the same cell at the end. So only the largest total can win:

- total of a cell = its gold + the largest total among the cells that can move into it

Step through the picture. The blue and orange cells can move into the purple one, and orange has the largest total. Watch the column before: its totals are finished before the next column reads them.

<figure data-figure="totals"></figure>

No better path is lost by keeping only the largest total. If a path came into a cell with a smaller total, we could swap in the larger one. The rest of the path would stay the same, and he would collect more. This is dynamic programming: each answer is built from smaller answers that are already final.

Three mistakes break it:

- **Reading past the edge.** The top row has nothing above it. In Python, index -1 quietly reads the bottom row instead. On `[[2, 9], [7, 1], [4, 4], [0, 6], [8, 3]]` that gives 17, but the answer is 16.
- **Forgetting the diagonal moves.** Going only straight right gives 9 on `[[1, 5], [9, 0]]`. The answer is 14.
- **Changing the totals while reading them.** The code reads `before` and writes `best`. With one list for both, the total above already belongs to the new column. On the first example that gives 28, but the answer is 20.

A mine with one column has no moves, so the answer is its largest cell.

Each of the N × M cells looks at three totals at most, so this takes O(N · M) time. A column reads only the column before it, so two columns of totals are enough. That is O(N) space.
