## Number the cells outward from the start

A move that lands closer to the target isn't always a good one. The knight often has to step away first. So we can't just head for the target.

The simplest way is to follow every route: all routes of one move, then all of two, and so on. The first length that ends on the target is the answer. But a cell has up to 24 moves. That gives up to 24 × 24 = 576 routes of two moves, and 331,776 of four. Some targets here need 30 moves.

Most of those routes pass through cells we have already been to. Suppose a cell was first reached in 2 moves. Reaching it again in 4 can't lead to anything shorter. So each cell needs only one visit, the first. Even the largest board has just 30 × 30 × 30 = 27,000 cells.

So write a number on each cell: the moves it took to reach it. The start gets 0. Keep a queue, a line where cells join at the end and are taken from the front. Take the front cell and try its 24 moves. Each blank cell it lands on gets a number one higher and joins the end.

The picture below does this on a board of size 3, from corner to corner. Watch the queue under the board. Every cell numbered 1 joins it before any cell numbered 2.

<figure data-figure="spread"></figure>

This is **breadth-first search**. The cells are the nodes of a graph, and the moves are its edges.

### Why the first number is the fewest moves

Cells leave the queue in order of their numbers: the 0, then every 1, then every 2. So before any cell gets a 3, every cell that two moves can reach has its number. A blank cell that gets a 3 could not have been reached sooner.

The search can stop as soon as the target gets its number. If the queue runs empty first, no route reaches the target. Then the answer is -1.

### The tempting mistake

It is easy to copy the eight flat knight moves and add a third coordinate that never changes. The picture below shows all that such a search can reach on the same board.

<figure data-figure="flat"></figure>

Eight cells get a number, all with z = 0. The target has z = 2, so the search returns -1, and the right answer is 2. The code avoids this by building its moves from every pair of different axes, in both orders. That gives 6 pairs with 4 choices of direction each, which is 24.

### Traps

- **Check all three coordinates.** Forget z, and on `center-to-corner-3` the knight leaves the board and comes back. The search returns 3, but no move from the centre stays on that board, so the answer is -1.
- **Start and target can be the same.** The start already has its number, so the search never reaches it again. Without the first check, `example-3` returns -1, not 0.
- **Number a cell when it joins the queue.** If it stays blank, it joins again and again. On `near-corners-30` the target is 30 moves away, and the queue fills with millions of repeats long before that.

### Cost

Each cell joins the queue at most once and tries 24 moves. That is O(size³) time, at most 27,000 × 24 = 648,000 moves. The numbers and the queue hold at most one entry for each cell, so the space is O(size³).
