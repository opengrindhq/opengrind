## Pattern

Give each node a column, then keep one node per column: the one closest to the top.

## Key insight

Columns are set by the path from the root: a left step is minus one, a right step is plus one. A node is seen from above only if no node closer to the root shares its column. Walking the tree level by level meets the closer nodes first, so the first node met in each column is the one to keep.

## Questions that lead there

1. What decides a node's column? Can two nodes share one?
2. When two nodes share a column, which one does a viewer from above see?
3. If you go down the left side fully before the right, can a deep node get to a column first?
4. Which walk meets the shallow nodes before the deep ones?
5. When you meet a node in a column you have already seen, what should you do with it?

## Traps

- **Depth first.** Ask whether a deep node can be reached before a shallow one in the same column. Let them run `shadow-trap`.
- **Keeping the last node.** Ask which node a viewer from above sees in a column with two nodes. Let them run `overwrite-trap`.
- **Ties at one depth.** Ask what the rule says when two nodes share a column and a depth. Let them run `zero-ties`.

## Prerequisites

- Binary trees and level-order traversal with a queue.
- Maps keyed by an integer.
