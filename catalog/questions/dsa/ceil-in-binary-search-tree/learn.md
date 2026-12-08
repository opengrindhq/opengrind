## Pattern

Search a binary search tree for the smallest value at or above a target. One path from the root is enough, because the order of the tree says which side can hold the answer.

## Key insight

A node at least the key is a candidate, and only the left side can hold a smaller one. A node below the key rules out its whole left side, so the walk goes right. The last candidate remembered is the answer.

## Questions that lead there

1. For the tree 8, 4, 12, 2, 6, 10, 14, which values are at least 5? Which is smallest?
2. Can a value on the right of a node be smaller than that node?
3. If a node is at least the key, can a smaller candidate be on its right?
4. If a node is below the key, what can you say about its left side?
5. When the walk ends at a leaf, is the leaf always the answer?
6. What should you return when no value is at least the key?

## Traps

- **Stopping at the wrong node.** Ask whether an ancestor of the place the search ends can be the answer. Let them run `ancestor-answer`.
- **Going right after a candidate.** Ask which side could still hold a smaller candidate. Let them run `left-subtree-answer`.
- **Mirroring the search.** Ask whether the answer is above the key or below it. Let them run `between-left-values`.

## Prerequisites

- Binary search tree order: left is smaller, right is larger.
- Walking a tree from the root one node at a time.
