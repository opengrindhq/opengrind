## Pattern

Walk the tree once and carry the values of the nodes above down to each child, so no node needs a search upward.

## Key insight

A node's grandparent is the parent value the node's own parent was given. If each node passes its value and its parent's value down, every node knows its grandparent without looking anywhere else.

## Questions that lead there

1. How would you find the grandparent of one node if you had only that node and no links upward?
2. If you searched the whole tree for each node's parent, how much work is that?
3. What does a child need from its parent to know its own grandparent?
4. What should the root send down, since it has no parent?
5. Does the walk need to visit the right side of the tree? Why not?

## Traps

- **Checking the parent instead of the grandparent.** Ask which node is two levels above the one being added. Let them run `trap-parent-parity`.
- **Skipping the right side.** Ask what happens to the subtrees that hang off the right. Let them run `trap-right-side`.

## Prerequisites

- Binary trees and their level order.
- Walking a tree with a stack or a queue.
- Passing values from a parent to its children.
