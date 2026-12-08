## Pattern

A rule that depends on each node's depth in a tree. Walk the tree row by row, and check each row against its own rule.

## Key insight

Each level is independent of the others except through its number. Parity comes from the level number, and the order rule only compares neighbours inside one level, so you never need to look at two levels together.

## Questions that lead there

- Which nodes must be compared with each other, and which need no comparison at all?
- If you visit the nodes in row order, what do you need to remember about the node just before the current one?
- What does the root's level number decide, and what does that do to its parity rule?

## Traps

- Numbering the root as level 1, which flips every parity rule: `one-node-even`.
- Accepting two equal values in one row as if they were in order: `equal-neighbours`.
- Carrying the previous value from the last node of one level into the first node of the next: `typical-four-levels`.

## Prerequisites

- Binary trees and their children
- Breadth-first walks with a queue
- Parity of integers
