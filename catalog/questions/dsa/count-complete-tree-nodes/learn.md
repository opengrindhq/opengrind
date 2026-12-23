## Pattern

Compare the lengths of a tree's two outer paths. Use a formula where the tree is full, and recurse where it is not.

## Key insight

In a complete tree, equal leftmost and rightmost paths mean every level is full, so h levels hold 2^h − 1 nodes. Otherwise at least one of the root's two sides is full, so only one side can split again.

## Questions that lead there

1. Show `question`. What does "complete" tell you about the last level?
2. How would you count the nodes of any binary tree? Show `every-node`, then step through it.
3. How many nodes does that visit for the biggest tree allowed?
4. If every level is full and there are 3 levels, how many nodes are there? And with h levels?
5. Which path from the root always reaches the last level?
6. Is that path enough to know the count? Show `left-path-only`, then step through it.
7. Which other path would show that the last level has a gap?
8. If the two paths have the same length, why can no node be missing?
9. If they don't, what do you do with the root's two sides? Show `outer-paths`, then step through it.
10. Can both sides of a node have a gap in the last level? What does that say about the cost?

## Traps

- **Assuming the tree is full.** Ask: "What if the last level is only partly filled?" Let them run `partial-last-six`.
- **Counting only the left side.** Ask: "Which nodes have you not counted yet?" Let them run `left-heavy-twelve`.
- **Forgetting the minus one.** Ask how many nodes one full level holds. Let them run `one-node`.
- **The empty tree.** Ask what a missing root should count as. Let them run `no-nodes`.

## Prerequisites

- Binary trees and their levels.
- Recursion on a tree: ask each side, then combine.
- Powers of two.
