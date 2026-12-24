## Pattern

Count arrangements by how they end. Each ending leaves a smaller board, whose count is already known. This is dynamic programming along a line.

## Key insight

Cut a cover at its last straight cut. The last block has one way when it is 1 or 2 columns wide, and two ways when it is wider. Going one column wider repeats the whole sum before it, so each count is twice the one before plus the one three back.

## Questions that lead there

1. Show `question`. Can you list every cover of a board 2 columns wide? What about 3 columns?
2. Show `last-blocks` with only the first cover. Where can you cut straight down without cutting a tile? What is left after the last cut?
3. Show the narrow blocks. Why aren't two upright dominoes one block?
4. A block starts with a tromino. Which row is ahead? What can go next? Show the 3-wide and 4-wide blocks.
5. How many ways are there to build a block 5 columns wide? And 50?
6. How many covers does an empty board have, and why isn't it zero?
7. Show `every-block`, then step through it. Which shares go in once, and which go in doubled?
8. Show `same-row`, then step through it. What does each row repeat from the row above? Which two things change?
9. So what is the shortest sum for the next count? Show `three-counts`, then step through it.
10. How large can one sum get when both counts are just under the modulus?

## Traps

- **Dominoes only.** Ask: "On a board 3 columns wide, can one tile cover three squares of a corner?" Let them run `three-columns`: dominoes alone give 3, not 5.
- **Only the shortest tromino block.** Ask what can sit between two trominoes. Let them run `four-columns`: stopping at blocks 3 wide gives 9, not 11.
- **One way for a tromino block.** Ask them to flip the block upside down. Let them run `three-columns`: it gives 4, not 5.
- **A 32-bit sum.** Ask what a signed 32-bit integer does with a sum near 3 billion. Let them run `wrap-trap`.
- **Taking the remainder only at the end.** Ask how fast the counts grow. Let them run `sixty-columns`, where a signed 64-bit integer has already overflowed.

## Prerequisites

- A loop that carries a few values from one pass to the next.
- Taking a remainder after each step to keep numbers small.
- Checking small cases by hand before trusting a formula.
