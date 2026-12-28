You are given `pairs`, a list of pairs `[x, y]` with `x < y`. The nodes are the numbers that appear in at least one pair.

Count the rooted trees on exactly these nodes that fit the pairs. A tree fits when both of these hold:

- In every pair, one of the two nodes is an ancestor of the other.
- Every two nodes where one is an ancestor of the other form a pair in the list.

A node's ancestors are the nodes on the path from the root down to it, not counting the node itself. A node can have any number of children. Two trees are different when some node has a different parent in each.

Return:

- `0` if no tree fits,
- `1` if exactly one tree fits,
- `2` if more than one tree fits.

<figure data-figure="question"></figure>

## Constraints

- `1 <= pairs.length <= 10^5`
- `1 <= x < y <= 500` for every pair `[x, y]`
- No pair appears twice.
