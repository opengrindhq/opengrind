## Pattern

A depth-first walk down a tree that carries the last two values above each node. No node ever has to look up.

## Key insight

A child's grandparent is its parent's parent. So each node hands its children two values, its own and its parent's, and every child already knows its grandparent's value when the walk reaches it.

## Questions that lead there

1. Show `question`. Pick the 9 at the bottom. Which node is its grandparent? Does the 9 count?
2. Which nodes can never count, whatever the values are?
3. A node has no link up. How could you still find its parent? Show `search`, then step through it.
4. Why do the looks grow so much faster than the number of nodes? What does every search do again?
5. When a walk from the root reaches a node, which nodes has it just passed?
6. What must a node hand to its child, so that the child knows its own grandparent's value?
7. One level further down, what happens to those two values?
8. What should the root start with, since nothing is above it?
9. Show `carry`, then step through it. Why is 8 added but 9 is not, although 9 has an even parent?
10. How many nodes can be waiting at once in a very deep tree?

## Traps

- **Checking the parent instead of the grandparent.** Ask which node is two levels above the one being added. Let them run `trap-parent-parity`.
- **Skipping the right side.** Ask what happens to the nodes under a right child. Let them run `trap-right-side`.
- **Starting the root with zeros.** Ask whether zero is even, and what that does to the root. Let them run `lone-node`.

## Prerequisites

- Binary trees: root, parent, child.
- Visiting every node with a stack or recursion.
- Testing whether a number is even.
