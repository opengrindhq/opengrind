## Compare each node with everything below it

For each node, walk its whole subtree and compare its value with every node found there. Keep the largest gap. This checks every ancestor pair, so it is correct. But a long chain of 5000 nodes makes each walk cover most of the tree, so the total work is O(n * depth), which is O(n^2) on a chain. At 5000 nodes that is still fast enough to pass, but it does far more work than needed.

## Walk down carrying the smallest and largest value so far

Walk from the root. With each node, carry the smallest and largest value on the path above it. The farthest any ancestor can be from a node is either the smallest or the largest value above it, so at each node the best gap to an ancestor is the larger of the node's value minus the smallest and the largest minus the node's value. Then pass the smallest and largest, updated with the node itself, to its children.

Take the third example, with the root 10, the left child 3 (children 1 and 6), and the right child 15 (children 12 and 20). Start at 10, with low and high both 10. Its gap is 0. Pass low 10 and high 10 to both children.

| Node | Smallest above | Largest above | Best gap here | Best so far |
|---|---|---|---|---|
| 10 | (none) | (none) | 0 | 0 |
| 3 | 10 | 10 | 7 | 7 |
| 1 | 3 | 10 | 9 | 9 |
| 6 | 3 | 10 | 4 | 9 |
| 15 | 10 | 10 | 5 | 9 |
| 12 | 10 | 15 | 3 | 9 |
| 20 | 10 | 15 | 10 | 10 |

The answer is 10. The smallest value in the whole tree (1) and the largest (20) never appear in the same check, because 1 is not above 20. The walk visits each node once, so the work is O(n) time. The stack can hold a whole chain of nodes at once, so the space is O(n) in the worst case.
