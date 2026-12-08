You get `pairs`, a list of pairs `[x, y]` with `x < y`. No pair appears twice. The nodes are the numbers that appear in some pair.

Count the rooted trees that fit the pairs exactly. A tree fits when two nodes form a pair if and only if one of them is an ancestor of the other. The root has no ancestors. Any other node's ancestors are the nodes on the path from the root down to it, not counting the node itself. A tree does not have to be binary. Two trees are different when some node has a different parent in the two trees.

Return 0 if no tree fits, 1 if exactly one tree fits, and 2 if more than one tree fits.

## Constraints

- `1 <= pairs.length <= 10^5`
- `1 <= x < y <= 500` for every pair `[x, y]`
- No pair appears twice.
