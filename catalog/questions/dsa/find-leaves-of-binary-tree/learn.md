## Pattern

Sorting nodes into groups by a number that says how far each node is from the bottom of the tree.

## Key insight

A node is removed in the round that equals its distance to the lowest leaf below it. A parent always waits for its children, so its round is one more than the largest round among its children. One walk that finishes the children before the parent sets every round.

## Questions that lead there

1. In which round does a leaf go, and in which round does its parent go?
2. Does a parent's round depend on its own depth, or on what is below it?
3. Can a node's round be worked out from its children's rounds alone?
4. In what order must the leaves of one round be listed?

## Traps

- **Following only the left side.** Ask which child a parent must wait for. Let them run `right-taller`, where the right side takes longer to clear.
- **Reversing a round.** Ask which side of the tree a round lists first. Let them run `two-leaves`.

## Prerequisites

- Walking a tree so that each child is finished before its parent.
- Reading a tree written in level order with gaps.
