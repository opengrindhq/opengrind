## Pattern

A walk down the tree that carries one number. Each node's answer depends on what is above it, and the walk passes that on.

## Key insight

A node is good when its value is at least the largest value above it. Passing down the largest value seen so far is enough, so each node needs only one number from its ancestors.

## Questions that lead there

1. Pick a node deep in the tree. Which nodes above it decide whether it is good?
2. Does a node further up matter if its parent is smaller than it?
3. What single number from the path above a node is enough to decide it?
4. How does that number change as you go from a node to its child?
5. How often does each node need to be visited?
6. What should the walk start with at the root, where nothing is above?

## Traps

- **Only the root.** Ask whether a node between the root and the node counts. Let them run `root-trap`.
- **Only the parent.** Ask what happens if the grandparent is bigger than the parent. Let them run `parent-trap`.
- **Starting from zero.** Ask what the starting value must be when the values can be negative. Let them run `negative-chain`.

## Prerequisites

- Depth-first and breadth-first walks of a binary tree.
- Passing a value from a parent to its children.
- Why a single walk can replace one walk per node.
