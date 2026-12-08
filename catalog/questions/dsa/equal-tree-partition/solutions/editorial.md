## Cut above every node

Removing one edge leaves two trees. The piece below the edge is the subtree of the node under that edge. So the answer is true when some non-root node has a subtree whose sum is exactly half the whole tree's sum.

Try every non-root node. Add up its subtree, and compare twice that sum with the total. Summing a subtree takes time proportional to its size, and the subtrees add up to O(n^2) work in the worst case, for example on a chain of 10000 nodes. The approach is correct, but it is too slow on the largest chains.

## Subtree totals in one pass

Every subtree's total can be built from its children's totals: a node's total is its own value plus the totals of its children. So visit the nodes so that every node comes before its descendants, then go through that list backwards. Each node's children are then done before the node itself.

Once every total is known, check each non-root node: if twice its total equals the whole tree's total, the cut above it works. Each node is visited a constant number of times, so this takes O(n) time and O(n) space for the totals.

Walking through example 1, `root = [0, 1, 2, 3]`:

- Node 3 has total 3.
- Node 1 has total 1 + 3 = 4.
- Node 2 has total 2.
- The root has total 0 + 4 + 2 = 6, the whole tree.

The non-root totals are 3, 4 and 2. Twice 3 is 6, the whole total, so the answer is `true`.
