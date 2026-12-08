## Pattern

Re-linking a chain of nodes, so that each one takes the place of the node above it.

## Key insight

The left side is a chain. Turn it from the bottom. Once a node's old left child has been turned, that child's left slot is empty, so the node's old right child can go there and the node itself can move to the right.

## Questions that lead there

1. Which node ends up at the top, and how do you find it?
2. After a node moves under its old left child, where can its old right child go?
3. Why must the bottom of the left side be handled before the node above it?
4. Which links must be cleared once a node has moved, and why?

## Traps

- **Turning only the root.** Ask what happens to the node at the bottom of the left side. Let them run `spine-three`.
- **Keeping an old link.** Ask what the old root's left link still points to after the move. Let them run `balanced-three`, where the old link makes a loop.
- **Dropping a right child.** Ask where the old right child of each node goes. Let them run `mixed-spine`.

## Prerequisites

- Reading a tree written in level order with gaps.
- Moving links between nodes without losing one.
