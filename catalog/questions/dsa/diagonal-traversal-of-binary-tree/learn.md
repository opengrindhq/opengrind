## Pattern

Breadth-first search where each node carries a label, and the answer is built by sorting nodes into buckets under that label.

## Key insight

Give each node a number that depends only on its parent's number and on which side it hangs from. Nodes with the same number form one diagonal. Walking level by level then fills each diagonal from top to bottom, so the buckets come out in the right order with no extra sorting inside them.

## Questions that lead there

1. Pick the root and its two children. Which child should keep the root's number, and which one should get a new one?
2. Follow a straight line of right children. What do all their numbers look like?
3. Follow a straight line of left children. What happens to the number at each step?
4. If two nodes share a number, which one should come out first?
5. Which walk over the tree meets the nodes top to bottom, with ties left to right?
6. Where would you keep the nodes for each number while you walk?

## Traps

- **Depth-first walk.** Ask which node on diagonal 1 is reached first, the deep one or the shallower one. Let them run `preorder-trap`.
- **Mirrored rule.** Ask which child keeps the parent's number. Let them run `mirror-trap`.
- **Grouping by depth.** Ask whether two nodes on the same level always share a diagonal. Let them run `complete-seven`.

## Prerequisites

- Binary trees and level order traversal.
- A queue, and the difference between breadth-first and depth-first order.
