## Search from each O cell

You can't judge an `O` by its four neighbours. An `O` with another `O` beside it might be part of a surrounded pair, or part of a long path that leads out to the edge. The whole region decides.

So search the region. Take each `O` in turn, and follow the `O` cells joined to it by a side. If the search reaches the edge of the grid, the region escapes, so leave it alone. If the search runs out of cells first, the region is surrounded, so turn all of it into `X`.

The picture below runs this on the last example. Rows and columns count from zero.

<figure data-figure="each-cell"></figure>

Watch the region at the top. Each of its three cells starts a search of its own, and each search ends with the same answer.

That repeated work is what makes this slow. Picture a long snake of `O` cells that touches the edge only at its far end. Most searches along it walk a large part of the snake before they get out. With m rows and n columns there can be about mn searches, each up to mn cells long. The time is O((mn)²). The space is O(mn), for the cells one search has seen and its stack.

## Flood in from the border

A region escapes when one of its cells is on the edge. So don't ask each region whether it can get out. Start at the edge and walk in: everything you reach can escape, and everything you miss is surrounded.

Mark every `O` on all four edges and put it on a stack. Take a cell off, and look at its four sides. Any `O` there with no mark can reach the edge through this cell, so mark it and put it on the stack too. Spreading out from a start like this is called a flood fill.

The picture below runs the flood on the same grid. Watch which `O` cells still have no mark when the stack is empty.

<figure data-figure="flood"></figure>

The code writes the mark into the grid itself, as `#`. That keeps the marked cells apart from the `O` cells nobody reached. One more pass over the grid settles both kinds: an `O` becomes `X`, and a `#` goes back to `O`.

<figure data-figure="settle"></figure>

### Why it is correct

If an `O` can reach the edge, there is a path of `O` cells from it to an edge cell. Walk that path backwards. The edge cell is marked at the start, and the flood then marks each next cell along the path. So the flood misses no cell that can escape. It also marks nothing else, because it only ever steps from a marked cell to an `O` beside it.

Two near-misses are worth running:

- **Checking only the four sides of each cell.** In test `pair-trap`, two `O` cells sit side by side inside a wall of `X`. Each has an `O` neighbour, so neither is changed. Both should be.
- **Leaving out one edge.** In test `bottom-edge-trap`, the region touches only the bottom row. A flood from the other three edges never finds it, so the region is wrongly captured.

### Cost

A cell is marked when it goes on the stack, so it goes on at most once. Each cell taken off checks four sides. The two passes over the grid visit each cell once. The time is O(mn). The space is O(mn), because the stack can hold a large share of the cells. A grid of all `O` cells starts with its whole border on the stack.
