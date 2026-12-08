## Pattern

Compute a value for each node from the values below it, and pass what each node computes up to its parent.

## Key insight

A node needs the totals of its two sides. If the children are handled first, each total is available exactly when the parent needs it, so no subtree is added twice.

## Questions that lead there

1. What does a node's new value depend on: its children, or everything below it?
2. If you change a node before reading the values under it, what do you read?
3. How many times would each node be added if every node re-added its own subtree?
4. What could a node give its parent so that the parent does not need to walk the subtree again?
5. What should a leaf give its parent, and what should its own value become?
6. In what order must the visits happen for a node's children to be ready when it needs them?

## Traps

- **Stopping at the children.** Ask: "Does a node's left side hold only its child, or everything below that child?" Let them run `trap-direct-children`.
- **Ignoring the right side.** Ask: "What does a node with no left child but a right child get?" Let them run `right-only-child`.
- **Leaves.** Ask: "What is the value of a node with no children after the change?" Let them run `single-root`.

## Prerequisites

- Recursion over a binary tree, with the base case for an empty node.
- Why a return value can carry information up to the caller.
