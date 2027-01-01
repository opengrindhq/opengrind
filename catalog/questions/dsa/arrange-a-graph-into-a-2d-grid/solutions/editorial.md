## Fill the cells and undo dead ends

We know which nodes touch, but not where any of them goes. The size of the grid isn't given either.

The size comes first. A grid of `rows × cols` has `2n - rows - cols` touching pairs. Only one size gives the number of edges we hold, apart from the same grid turned on its side.

Then fill the cells in reading order. The first cell takes any node. Every later cell takes an unused node joined to the one above it and the one to its left. When nothing fits, an earlier choice was wrong: take the last node out and try another. This is called backtracking.

The picture below fills the first example. Watch the pink cell: one early choice goes wrong, and it only shows three cells later.

<figure data-figure="fill"></figure>

It never misses a layout, because it tries every node that could go in a cell. But a wrong choice can stay hidden for a whole row. After the first two cells there are at most 3 nodes to try each time, so the worst case is O(n × 3ⁿ) time. The graph and the grid take O(n + m) space, where `m` is the number of edges. With 50,000 nodes this is far too slow. We need to know a node's cell without guessing.

## Place each node by its steps from two corners

Start at a corner and count the fewest steps to a node. In a grid that path only goes right and down. So the count is the node's row plus its column. One count isn't enough, since several cells share the same sum. A second corner settles it.

### Find the size and two corners

With at least two rows and two columns, a corner is the only cell with exactly two neighbours. Pick any one and call it the top left. The farthest node from it is the opposite corner, at `(rows - 1) + (cols - 1)` steps. That gives `rows + cols`, and `rows × cols` is `n`, so both are known.

The second corner must be at the other end of the top row. That is a node with two neighbours, exactly `cols - 1` steps from the first. The picture below finds all of this for the first example.

<figure data-figure="two-corners"></figure>

The step counts come from a breadth-first search (BFS), which visits nodes in rings: one step away, then two, and so on.

### Place every node

Call the counts `a`, from the top left, and `b`, from the top right. Then `a = row + col` and `b = row + (cols - 1 - col)`. Subtract them and the row disappears:

- `col = (a - b + cols - 1) / 2`
- `row = a - col`

The picture below places the nodes one by one. Watch the two grids of steps: each count leaves a few cells, and only one cell is left by both.

<figure data-figure="place"></figure>

### Why it's correct

The edges are promised to form a grid, so some valid layout exists. We can flip it until our first corner is the top left, and turn it so the longer side runs across. In that layout the two counts give each node exactly one cell. So the cells we work out are that layout.

Any other corner won't do as the second one. On the test `three-by-five`, a corner down the short side is 2 steps away, not 4, and the sums point outside the grid.

A grid with one row or column has no corner with two neighbours: its ends have one. So when some node has just one neighbour, walk the path from it and return that single row. The second example, `0, 2, 3, 1`, is such a path.

### Cost

Building the neighbour lists and running two searches each look at every node and edge a fixed number of times. Placing a node is one sum. That is O(n + m) time. The lists, counts and grid take O(n + m) space.
