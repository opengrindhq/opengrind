## Pattern

A depth-first walk down a tree that carries a running maximum. Each node's answer depends on what is above it, so the walk hands that down.

## Key insight

A node is good when it is not smaller than the largest value above it. So each node needs one number from its ancestors, and a child's number is the larger of its parent's number and its parent's value.

## Questions that lead there

1. Show `question`. Pick the 3. Which nodes decide whether it is good?
2. Is it enough to compare a node with its parent? Show `parent-only`, then step through it to the 3.
3. How would you check a node with no cleverness at all? Show `walk-up`, then step through it.
4. Which node is read again and again in those walks? How long can the walks get in a chain of 100,000 nodes?
5. Of all the values above a node, which single one is enough to decide it? Why?
6. If you know that number for a node, how do you get it for its children?
7. What should the root's number be, with nothing above it?
8. Show `carry`, then step through it. Why does the child of 6 wait with 6, but the child of 2 wait with 4?
9. What if a value above is equal to the node's own?

## Traps

- **Only the root.** Ask whether a node between the root and this one counts. Let them run `root-trap`.
- **Only the parent.** Ask what happens when the grandparent is bigger than the parent. Let them run `parent-trap`.
- **Starting from zero.** Ask what the first number must be when every value is negative. Let them run `negative-chain`.
- **Leaving out ties.** Ask whether an equal value is a bigger one. Let them run `example-2`.

## Prerequisites

- Walking a binary tree with a stack or recursion.
- Passing a value from a parent to its children.
