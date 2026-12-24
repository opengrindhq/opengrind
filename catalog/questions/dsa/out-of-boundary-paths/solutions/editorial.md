## Try every move sequence

One move is easy: count the sides of the ball's cell that open to the outside. The trouble starts with the paths that stay on. Each stands on a new cell, with four moves of its own.

So follow every path. Write a function that asks one question: from this cell, with this many moves left, how many paths leave the grid? A move that leaves counts one path. A move that stays on asks the same question of the next cell, with one move fewer.

The picture below runs this on the fourth example, a 2 by 3 grid with three moves. The small grid shows the cell being worked out, in purple, and its ways off, in green. Watch the last column of the tree: the same cells turn up more than once.

<figure data-figure="every-path"></figure>

It is correct, because each path is followed once and counted at the move that ends it. But every cell can branch four ways, so the time is O(4^max_move). With 50 moves it never finishes. The space is O(max_move), for the calls open at once.

## Count the paths on each cell after each move

In the tree, three paths met on cell `(0, 1)` with one move left. From there on, all three have the same ways to leave. So there is no need to keep them apart. Keep one number for the cell: how many paths stand on it.

That gives the whole method. Hold one number for each cell, with 1 on the start. To make a move, begin a new grid of zeros. Every cell adds its number to each neighbour in the new grid. For each side that opens to the outside, it adds its number to the answer instead.

The picture below does this on the same example. Watch the second move: cell `(0, 1)` receives paths from three cells, and one number holds them all.

<figure data-figure="spread"></figure>

This is dynamic programming over moves and cells: the numbers after a move come only from the numbers before it.

### Why it is correct

Before the first move the numbers are right: one path, on the start. Suppose they are right after some move. A path reaches a cell only from one of its neighbours, so adding the neighbours' numbers gives the right number after the next move. A path that leaves is added to the answer once. It is on no cell after that, so it is never counted again.

Three slips break it:

- **Adding only the exits of the last move.** A path may leave early and still counts. On a single cell with two moves, the answer is 4, but this gives 0.
- **Stopping one move early.** On a 1 by 2 grid with one move, the answer is 3, but this gives 0.
- **Writing into the grid you are reading.** A path could then move twice in one move. Use a second grid.

### Cost

Each move visits `m × n` cells and tries four directions, so the time is O(max_move · m · n). For the largest input that is 50 × 50 × 50 × 4 = 500,000 small steps. Two grids are kept at a time, so the space is O(m · n).

Take the remainder at every addition. The counts can grow almost four times with each move, and would soon overflow a 64-bit integer.
