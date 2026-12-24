## Pattern

Carry a position with each node, group the nodes by it, and choose a walk whose own order is already the order the answer wants.

## Key insight

A column is read from the top down, and left to right inside a row. A level-order walk visits the whole tree in that order, so each value goes at the end of its column's list and nothing inside a column needs sorting.

## Questions that lead there

1. Show `question`. If a node is in column 3, which columns are its two children in?
2. In column 0, why does the 8 come before the 4?
3. Suppose we visit the whole left side first and add each value to its column's list. What could go wrong? Show `depth-first`, then step through it.
4. The 3 got into column 1 before the 7. What would we have to store to repair that afterwards?
5. In what order would we have to visit the nodes so that adding at the end is always right?
6. Which walk visits the tree in that order, and what does it keep while it runs?
7. Show `level-order`, then step through it. When the 7 is visited, where is the 3?
8. The 8 and the 4 share a row and a column. What put the 8 first?
9. The lists are full. In what order do we return them?

## Traps

- **Walking depth first.** Ask: "Can a node low on the left side be met before a higher one on the right side?" Let them run `dfs-order-trap`.
- **Queueing the right child first.** Ask: "Two nodes share a row and a column. Which one has to leave the queue first?" Let them run `same-row-same-column`.
- **Sorting a column by value.** Ask: "Does the statement say anything about the smaller value?" Let them run `shared-columns`.
- **Returning the columns in the order they were found.** The root's column is found first, but it is rarely the leftmost. Let them run `left-chain`.
- **Forgetting the empty tree.** Ask what the queue would hold if there is no root. Let them run `empty-tree`.

## Prerequisites

- Binary trees, and their left and right children.
- A queue, and a map from a key to a list.
