## Pattern

Measure the two outer edges of the tree. Use a formula where the tree is full, and recurse where it is not.

## Key insight

In a complete tree, equal leftmost and rightmost paths mean every level is full, so the count is a formula. Otherwise one child's subtree is full and answers at once, so the cost stays small.

## Questions that lead there

1. Visiting every node works. How many nodes would that visit for the biggest tree allowed?
2. What do the leftmost and rightmost paths from the root tell you about the last level?
3. If both paths have the same length, how many nodes does the tree hold?
4. If they do not, which of the root's two subtrees is full?
5. What does that let you skip?

## Traps

- **Assuming the tree is full.** Ask: "What if the last level is only partly filled?" Let them run `partial-last-six`.
- **Following only the left side.** Ask: "Could the right subtree hold anything you have not counted?" Let them run `left-heavy-twelve`.
- **The empty tree.** Ask what a missing root should count as. Let them run `no-nodes`.

## Prerequisites

- Binary trees and their levels.
- Powers of two, and how many nodes a full tree of a given height holds.
