## Place each node as the tree is walked

The statement hands us a formula for every cell. The hard part is seeing why the steps have those sizes. Once that is clear, the code is short and easy to get right.

### Why one column isn't enough

Try the simplest spacing first: every child sits one column from its parent. The picture below does that on the last example. Watch the column under the root.

<figure data-figure="one-column"></figure>

Going left then right leads to the same cell as going right then left. So the two sides of the root overwrite each other. The first steps must be wide enough to keep whole branches apart.

### Give each side its own columns

Start from the bottom. A leaf in the last row needs one column. A node above it needs a column for itself, plus the room of a full branch on each side. So the widths grow as 1, 3, 7, 15. A tree of height `H` needs `2^(H+1) - 1` columns.

Now read that from the top. The root stands in the middle column, and each side owns half of what is left. A child goes in the middle of its half, then splits that half the same way.

The picture below runs this on the same tree. Watch the blue and orange halves shrink from one row to the next.

<figure data-figure="halves"></figure>

The middle of a half is `2^(H - r - 1)` columns away from a node in row `r`. Here that gives 2 from the root and 1 from the next row. In a tree one level deeper, the steps are 4, 2 and 1.

So the code has two parts. First find `H`: a missing node has height -1, and any other node is one more than its taller child. Then make a grid of empty strings and walk the tree from the root. Each call gets a node, its row and its column. It writes the value, works out the step, and calls itself for each child that exists. This walk is a depth-first search that carries a position.

### Why it is correct

The two halves of a node share no column, and neither includes the node's own. Everything below a node stays inside its own half. So two nodes never land in one cell.

The step depends on the row and on the height of the whole tree, nothing else. A tempting slip is to use the height of the node's own branch. A full tree hides this, because all its branches in a row are equally tall.

The test `shallow-branch` catches it. Its root 1 has children 2 and 3, with one more level under 2 and two more under 3. The slip gives node 2 a step of 1 and node 3 a step of 2. But both are in row 1 of a tree of height 3, so both must take a step of 2. Node 4, the right child of 2, lands in column 4 instead of 5.

### Cost

Let `n` be the number of nodes. Finding the height visits each one once, and so does placing them. That is O(n) time.

The grid has `H + 1` rows of `2^(H+1) - 1` cells, and every cell must be filled, even the empty ones. That adds O(H × 2^H) time, and the same space for the grid. The calls in progress take only O(H) more. With at most 10 levels, the grid never has more than 10 × 1023 cells.
