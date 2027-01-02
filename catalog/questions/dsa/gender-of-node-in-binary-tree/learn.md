## Pattern

Tracing one node back to the root, one level at a time, in place of building the tree.

## Key insight

A left child has its parent's letter and a right child has the opposite, and the position says which child it is. So climb from position `k` to the root, and track only whether the answer is the same as the node we stand on or the opposite.

## Questions that lead there

1. Show `question`. What are the letters on level 3?
2. How would you find the answer with no cleverness at all? Show `build-levels`, then step through it.
3. How many nodes did we fill to read one? How many are on level 50?
4. Look at the green node in the last step. Which nodes above it decide its letter?
5. Which position is the parent of position 7? And of position 8? What is the rule for any `k`?
6. How can you tell from `k` alone whether a node is a left or a right child?
7. Show `walk-up`. We don't know the parent's letter yet. What can we still say about the answer? Step through it.
8. The path passes two right children. What do they do together?
9. How many steps does the climb take from level 50?

## Traps

- **Answering from odd or even alone.** Ask: "Position 3 has its parent's letter. What is that letter?" Let them run `level-three-third`.
- **Flipping at the left children.** Ask which child has its parent's letter. Let them run `second-level-left`.
- **Rounding the wrong way.** With `k // 2`, the parent of position 1 comes out as 0. Ask what it should be. Let them run `level-three-first`.

## Prerequisites

- A binary tree: root, parent, left child, right child, level.
- Integer division, and odd and even numbers.
