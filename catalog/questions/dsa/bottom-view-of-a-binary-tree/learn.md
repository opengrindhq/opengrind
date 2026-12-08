## Pattern

Give each node a column, then keep one node per column: the one furthest from the root.

## Key insight

A node is seen from below only if no node further down shares its column. Walking the tree level by level meets the deeper nodes later, so the last node met in each column is the lowest one. On a tie in depth, the node further right is met later, and that is the one the rule keeps.

## Questions that lead there

1. What decides a node's column? Can two nodes share one?
2. When two nodes share a column, which one does a viewer from below see?
3. Which walk meets the deep nodes after the shallow ones?
4. If two nodes in a column are at the same depth, which one comes later in the walk?
5. What should a node do to the entry for its column when it is met?

## Traps

- **Keeping the first node.** Ask which node is furthest from the root in a column. Let them run `bottom-deep`.
- **Breaking ties the wrong way.** Ask which of two nodes at the same depth comes later from the left. Let them run `tie-later`.

## Prerequisites

- Binary trees and level-order traversal with a queue.
- Maps keyed by an integer.
