## Pattern

Give each item a key that says where it belongs, then walk the structure in an order that already puts the items in the right sequence inside each key.

## Key insight

Column numbers come from the path to a node. The walk that visits rows from the top, and left before right, fills each column in exactly the order the answer needs, so nothing has to be sorted inside a column.

## Questions that lead there

1. What column is a left child in, compared with its parent?
2. Which nodes can share a column? Can two of them also share a row?
3. If a node is deep in one branch, could a shallower node in the same column still be found later?
4. Which walk visits the tree one row at a time?

## Traps

- **Depth-first walk.** Ask which node the column should list first. Let them run `dfs-order-trap`.
- **Same row and column.** Ask which of two nodes in one spot is further left. Let them run `same-row-same-column`.

## Prerequisites

- Binary trees and their left and right children.
- A queue, and the difference between depth-first and breadth-first walks.
