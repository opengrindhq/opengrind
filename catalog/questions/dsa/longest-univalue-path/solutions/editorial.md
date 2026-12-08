## Check every pair of nodes

Any path has two ends. For each pair of nodes that hold the same value, walk up from both until the two walks meet, then check every node on the way. Keep the longest path that passes the check.

This is correct, but it repeats work. A tree of 10,000 nodes has about 5 × 10^7 pairs, and each pair walks up the tree. That is O(n² × h) time, where h is the depth, and O(n) space. On large trees this is too slow.

## One bottom-up pass

Ask a simpler question at each node: how far can a run of equal values go down from here? The answer comes from the children. A child extends the run by one edge only if it holds the same value as this node. Find the run through the left child and the run through the right child.

A path topped at this node uses both runs, so add them and keep the best. A path going up through this node can use only one run, so return the longer one to the parent.

Every node is visited once. The time is O(n), and the space is O(h) for the recursion.

## Walkthrough on the first example

The tree is `[2, 2, 2, 2, null, 2, null]`: the root has a left child B and a right child C, B has a left child D, and C has a left child E. All hold 2.

| Node | Left run | Right run | Best so far | Returns |
|---|---|---|---|---|
| D (no children) | 0 | 0 | 0 | 0 |
| B | 1 (through D) | 0 | 1 | 1 |
| E (no children) | 0 | 0 | 1 | 0 |
| C | 1 (through E) | 0 | 1 | 1 |
| Root | 2 (through B) | 2 (through C) | 4 | 2 |

The best path is D, B, root, C, E: four edges. The answer is 4.
