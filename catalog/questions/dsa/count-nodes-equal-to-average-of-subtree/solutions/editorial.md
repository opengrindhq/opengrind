## Walk every subtree from scratch

For each node, walk its whole subtree to get the sum and the count. Compare the node's value with the sum divided by the count, rounded down, and count the matches. Each node's subtree is walked once for itself and again for each ancestor, so the time is O(n²) in the worst case, a chain. With at most 1000 nodes that is at most about half a million steps, so this method is a fine first answer.

## One post-order pass

Visit the children before the parent. Each call returns the sum and the size of its subtree: the node's value plus its children's sums, and one plus its children's sizes. At each node the total and size are known, so the average is `total // size`, and the node counts if its value equals it.

Each node is visited once and does constant work, so the time is O(n). The stack depth is the height of the tree.

On the first example, `root = [6, 4, 9, 4, 2, null, 9]`, the calls finish in this order:

| Node (value) | Sum | Size | Average | Counts? |
|---|---|---|---|---|
| left leaf 4 | 4 | 1 | 4 | yes |
| leaf 2 | 2 | 1 | 2 | yes |
| node 4 | 10 | 3 | 3 | no |
| right leaf 9 | 9 | 1 | 9 | yes |
| node 9 | 18 | 2 | 9 | yes |
| root 6 | 34 | 6 | 5 | no |

The count is 4.
