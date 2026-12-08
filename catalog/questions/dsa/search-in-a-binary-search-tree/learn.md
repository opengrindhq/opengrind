## Pattern

Use the order of a sorted structure to throw away half of the candidates at every step.

## Key insight

In a binary search tree, one comparison with a node tells you which whole side can hold the target. Following that side, one step at a time, finds the node or shows that it is absent.

## Questions that lead there

1. What does comparing val with the root tell you about the rest of the tree?
2. If val is smaller than a node, which subtree can it be in?
3. How many nodes do you look at on a path from the root to a leaf?
4. What happens when the path reaches a missing child?
5. What should you return when no node holds val: the last node you saw, or nothing?
6. Why does a node's subtree have to be returned, not just its value?

## Traps

- **Swapping the sides.** Ask which side holds the smaller values. Let them run `trap-direction`.
- **Returning the last node seen.** Ask what the walk should give back when it runs out. Let them run `trap-last-visited`.
- **Looking only at the children.** Ask how far down the target can be. Let them run `balanced-deep-hit`.

## Prerequisites

- Binary trees and their levels.
- The search tree rule: smaller values to the left, larger to the right.
