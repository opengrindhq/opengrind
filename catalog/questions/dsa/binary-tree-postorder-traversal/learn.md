## Pattern

Walking a tree so that every node comes after both of its sides, with a pile of nodes that are waiting their turn.

## Key insight

A node's value is recorded after its whole left side and its whole right side. Walk down the left side first, keeping each node you pass. When the top node has no right side left to do, record it. Remembering the node you recorded last tells you when a right side has just finished.

## Questions that lead there

1. For a root with a left child and a right child, which values come before the root?
2. In a larger tree, when is a node's value allowed to be recorded?
3. When you reach a node with no left child, what comes next?
4. Where do the nodes you have walked past but not yet recorded wait?
5. How can you tell that a node's right side has just finished?

## Traps

- **Recording before the sides.** Ask where the root's value sits in the list. Let them run `preorder-trap`.
- **Right side first.** Ask which side is finished first in the order. Let them run `mirror-trap`.
- **Recording between the sides.** Ask whether the root comes before or after its right child. Let them run `inorder-trap`.

## Prerequisites

- Binary trees: nodes, children, and what a subtree is.
- A stack, used as a pile of items to handle later.
