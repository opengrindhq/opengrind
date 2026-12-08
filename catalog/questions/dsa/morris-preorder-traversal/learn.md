## Pattern

Walk a tree in preorder without a stack, by borrowing the empty right links of the tree itself.

## Key insight

Preorder records a node before anything below it. So the node is recorded on the walk down, at the moment its temporary link is made, and the second visit only undoes that link.

## Questions that lead there

1. Which value must come out first in preorder?
2. At a node with no left child, what is the next value in preorder?
3. At a node with a left child, when is the right moment to record it?
4. Where does the rightmost node's empty right link point, and why does that help you come back?
5. When the walk comes back through the link, what should happen, and should anything be recorded?

## Traps

- **Recording too late.** Ask which value a preorder list starts with. Let them run `balanced-bst`.
- **Recording twice.** Ask how many times the walk reaches a node that has a left child. Let them run `two-nodes`.

## Prerequisites

- Binary trees and the three depth-first orders.
- Pointer updates on a linked structure.
