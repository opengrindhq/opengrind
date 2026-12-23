## Try every path

The hard part is that the best next step isn't always on the best path. A small cell can lead down to large ones, and you can't see that from where you stand.

The picture below shows it going wrong. The path starts at the smallest top cell and always steps to the smallest cell in reach. Watch where the second step leaves it.

<figure data-figure="greedy"></figure>

So no step is safe to pick by its own value. The simple fix is to try them all. From a cell, ask each cell it can step to for the smallest sum from there to the bottom. Add this cell's value to the smallest answer. A cell in the bottom row answers with its own value.

Step through the picture, which uses a small grid of two rows. Each tree holds every path from one top cell, and each box shows the smallest sum from its cell to the bottom. Watch the blue and orange cells. Both are worked out in each tree, and their answers never change.

<figure data-figure="every-path"></figure>

This is correct, because every falling path is one route down one of the trees. It is also slow. Each row can multiply the number of paths by three, so 100 rows give far too many.

There are `n` cells to start from, so that is O(n · 3ⁿ) time. The recursion goes one call deep per row, so it takes O(n) space.

## Best sum to each cell, row by row

The trees repeat work because they ask about the same cells again. So work out one number for each cell, once: the smallest sum of a path from the top row down to it.

A path into a cell comes through one of the cells above that can step to it. There are three of them, or two at an edge. Whichever way the path came, it adds the same cell at the end. So only the smallest sum above can win:

- smallest sum to a cell = its value + the smallest of the sums above it

Step through the picture. The blue and orange sums can lead to the purple cell, and the orange one is the smallest. Watch the row above: its sums are finished before the next row reads them.

<figure data-figure="sums"></figure>

No path is lost by keeping only the smallest sum. If a path went through a cell with a larger sum, we could swap in the smaller one. The rest of the path would stay the same, and the total would drop. This is dynamic programming: each answer is built from smaller answers that are already final.

Three mistakes break it:

- **Reading past the edge.** A cell in the left column has nothing above and to its left. In Python, index -1 quietly reads the last column instead. On `[[9, 9, 1], [0, 9, 9], [9, 9, 9]]` that gives 10, but the answer is 18.
- **Forgetting the diagonals.** Reading only the cell straight above gives 9 on `[[9, 1], [0, 9]]`. The answer is 1.
- **Changing the sums while reading them.** The code reads `above` and writes `best`. With one list for both, the sum to the left already belongs to the new row. On `[[-1, -2], [-3, -4]]` that gives -9, but the answer is -6.

Each of the n² cells looks at three sums at most, so this takes O(n²) time. A row reads only the row above it, so two rows of sums are enough. That is O(n) space.
