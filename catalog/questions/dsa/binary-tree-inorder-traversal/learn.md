## Pattern

Walking a tree in an order decided by where each node sits relative to its two sides, using a pile of nodes waiting their turn.

## Key insight

A node's value is recorded after its whole left side and before its whole right side. Walking down the left side first and pushing each node as you pass it keeps the nodes waiting to be recorded. When one is popped, its left side is done, so you record it and move to its right child.

## Questions that lead there

1. For a root with a left child and a right child, which value comes first in the order?
2. In a larger tree, when is a node's value allowed to be recorded?
3. When you reach a node that has no left child, what must happen next?
4. Where do the nodes you have walked past but not yet recorded wait?
5. After you record a node, where does the walk go next?

## Traps

- **Recording before the left side.** Ask where the root's value sits in the list. Let them run `preorder-trap`.
- **Dropping the right side.** Ask what happens to a node whose only child is on the right. Let them run `forget-right-trap`.
- **Right side first.** Ask which side the order starts with. Let them run `mirror-trap`.

## Prerequisites

- Binary trees: nodes, children, and what a subtree is.
- A stack, used as a pile of items to handle later.
