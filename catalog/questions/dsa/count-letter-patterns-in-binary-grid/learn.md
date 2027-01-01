## Pattern

Sliding window over a grid: look at every 3 by 3 block once, and run two small tests on it.

## Key insight

A block can match at most one letter, and whether it stands alone depends only on the 12 cells beside it. So one look at each block settles it, with a fixed amount of work.

## Questions that lead there

1. Show `question`. What does a matching block need, besides the right nine cells?
2. How many cells share an edge with a 3 by 3 block? What if some of them are outside the grid?
3. How would you count just the H blocks? Then the I blocks and the T blocks?
4. Show `three-walks`, then step through it. How many times is each block read?
5. Could one block be both an H and a T? What does that let you do in a single walk?
6. If the nine cells match no letter, do the cells around the block matter?
7. Show `one-walk`, then step through it. At the first block, why doesn't the nearby 1 stop the H?
8. At the last block, the red 1 touches only a 0 of the T. Why does it still spoil it?
9. Which top left corners leave room for a whole block?

## Traps

- **Ignoring the cells around the block.** Ask: "Is a matching shape enough?" Let them run `shared-column-h`.
- **Checking only beside the letter's 1s.** Ask what sits at the bottom right of a T, and what may sit next to it. Let them run `touched-t`.
- **Checking the corner cells too.** Ask whether a cell that meets the block at a corner shares an edge with it. Let them run `corner-touching-is`.
- **Stopping one corner early.** Ask how many blocks a 3 by 3 grid holds. Let them run `bare-h`.
- **Reading outside the grid.** A block at the edge has fewer than 12 neighbours inside. Let them run `corner-i`.

## Prerequisites

- Nested loops over the rows and columns of a grid.
- Checking that a position is inside the grid before reading it.
