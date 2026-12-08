## Pattern

Depth-first traversal of a tree, where a node is handled before any of its children.

## Key insight

The order is the same as reading a tree's outline from the top down: a node's line comes first, then each child's whole block in turn. A recursive call handles one block; a stack holds the blocks still to read, so the leftmost must be on top.

## Questions that lead there

1. For a root with children A, B and C, what comes after the root's value?
2. After A's value, what comes next if A has children of its own?
3. When a node has several children, which one should be handled first?
4. If you keep the waiting nodes on a stack, in what order must you push the children so the leftmost comes off first?
5. How deep can the stack grow, and how does that compare with the number of nodes?

## Traps

- **Swapping siblings.** Ask which child the stack hands back first. Let them run `trap-sibling-order`.
- **Reading level by level.** Ask whether a child's own children come before its brothers. Let them run `trap-breadth-first`.

## Prerequisites

- Recursion over a tree, with a base case for an empty node.
- Stacks, and that a stack reverses the order things are pushed in.
