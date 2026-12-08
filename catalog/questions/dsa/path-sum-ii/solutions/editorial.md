## Search from the root for each leaf

Find every leaf first. For each leaf, search the tree from the root until you reach it, keeping the values on the way. That list is the path from the root down to the leaf. Add it up and keep it if the sum equals the target.

This is correct and easy to get right. But every leaf costs a full search of the tree, so the work is the number of leaves times the number of nodes. A tree of 5,000 nodes with about 2,500 leaves is about ten million steps. It is O(n²) time.

## Walk down with one running list

Visit the tree once, going all the way down one side before the other. Keep one list of the values on the current path, and one running total. Entering a node adds its value to both. Leaving it removes them. When you reach a leaf whose total equals the target, copy the list into the answers.

The list always holds exactly the path to the node you are at, because you remove each value on the way out. Each node is entered and left once, so the walk is O(n) time, plus the cost of copying each answer. The stack holds one entry per node on the current path, so the space is O(h), where h is the height of the tree.

On the first example, `[7, 3, 8, 1, 5, null, 9, null, 2]` with target 15:

| Leaf | Path | Sum | Matches? |
|---|---|---|---|
| 5 | 7, 3, 5 | 15 | yes |
| 2 | 7, 3, 1, 2 | 13 | no |
| 9 | 7, 8, 9 | 24 | no |

Only the first leaf is copied into the answers.
