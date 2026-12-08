## Pattern

Walk a tree in order without a stack, by borrowing the empty right links of the tree itself.

## Key insight

A node with a left subtree has a rightmost node inside that subtree. That node's right link is empty, so it can carry a link back up. Use it once to return, then remove it. The tree is restored by the time the walk ends.

## Questions that lead there

1. Which node is the first one inorder can record? Walk there.
2. At a node with no left child, what comes next in inorder?
3. At a node with a left child, which node comes just before it in inorder?
4. Where does that node's right link point, and what could you point it to instead?
5. When the walk comes back through that link, what has to be undone before you continue?

## Traps

- **Recording too early.** Ask when the node's own value should come out, relative to its left subtree. Let them run `balanced-bst`.
- **Going left after a leaf.** Ask where the walk should go after a node with no left child. Let them run `right-chain`.

## Prerequisites

- Binary trees and the three depth-first orders.
- Pointer updates on a linked structure.
