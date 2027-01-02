## Look at every starting cell

You may start anywhere, move any distance, and stop after any number of moves. That looks like far too many choices to try.

Most of them don't matter. The picture below takes two moves on the fourth example, then adds up their scores.

<figure data-figure="chain"></figure>

The middle value is added by one move and taken away by the next. This happens at every stop, however long the chain is. So a chain scores its last value minus its first. One move from the first cell to the last is allowed too, and it scores the same.

That leaves one question: which pair of cells has the largest difference, when the second can be reached from the first?

Take each cell as the end. Read every cell that can reach it, and keep the lowest value. The end's own value is fixed, so the lowest start gives its best gain.

<figure data-figure="every-start"></figure>

This is correct, because every start is read for every end. But a cell near the bottom right reads almost the whole grid. With `m × n` cells, that is O((m × n)²) time and O(1) space. A grid of 100,000 cells needs billions of reads, which is too slow.

## Track the lowest value up and to the left

Neighbouring cells read almost the same starts. If each cell remembered the lowest value it found, the next one could reuse it.

For each cell, remember the lowest value in the rectangle from the top-left corner down to that cell, its own value included. Now look at any end cell. The picture below shows where its starts are.

<figure data-figure="two-areas"></figure>

A start is in a higher row, so it is in the rectangle that ends just above. Or it is in the same row, so it is in the rectangle that ends just to the left. Two remembered values therefore cover every start.

Go row by row, left to right, so both values are ready when a cell needs them. At each cell, do three things in this order:

1. Take the smaller of the values remembered above and to the left. That is the lowest start.
2. Subtract it from the cell's value, and keep the best gain.
3. Remember the smaller of that lowest start and the cell's own value.

In the picture below, watch the grid of lowest values. Each step reads at most two of its cells and fills one.

<figure data-figure="lowest-walk"></figure>

A remembered lowest value for every rectangle that starts at the corner is called a prefix minimum. Building each answer from the cells above and to the left is dynamic programming on a grid.

### Why nothing is missed

The two rectangles hold every start and never the cell itself, so each gain is a real move. It is also the best move into that cell, because no start is lower. We keep the largest gain over all cells, so the best pair is found.

### Where it goes wrong

- **Reading only the two values next to a cell.** The best start may be further away. On `[[1, 7, 8], [9, 2, 10]]` this returns 8, but the answer is 9, from the 1 to the 10.
- **Keeping one lowest value for the whole walk.** It may sit up and to the right, where it can't reach the cell. On `[[9, 2], [8, 1]]` this moves from the 2 to the 8 and returns 6. The answer is -1.
- **Starting the best score at 0.** At least one move is required. In the second example every move loses points, so the answer is -1.

### Cost

Each cell takes constant work, so this is O(m × n) time. One remembered value per cell is O(m × n) space. A cell only needs the row above and its own row, so a single row of `n` values is enough if memory matters.
