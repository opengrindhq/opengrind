## Pattern

Trying a short pattern at every possible starting point, then matching it one step at a time along the structure.

## Key insight

The path may start at any node, so the search must try every node as a start. From one start, the list is matched step by step, and a branch stops as soon as one value fails. Since a node and a list position fix the start, each pair is checked at most once.

## Questions that lead there

1. Where may the matching path begin? What does that say about how many starting points to try?
2. From one starting node, how many children can the next list value be on?
3. When one child matches and its path dead-ends, what should happen to the other child?
4. Can the same node be reached from two different starts at the same list position?
5. How much work is one start, and how many starts are there?

## Traps

- **Only the root.** Ask where the statement says the path must begin. Let them run `start-below-root`.
- **Committing to one child.** Ask what happens when the child that matches leads to a dead end. Let them run `left-dead-end`.
- **Stopping on a prefix.** Ask whether three matching values mean the list matches. Let them run `left-branch-dead-end`.

## Prerequisites

- Recursion over a binary tree.
- Walking a linked list node by node.
