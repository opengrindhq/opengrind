## Pattern

Work out each cell of a new grid from a fixed-size block of the old one. One pair of loops moves the block, another reads inside it.

## Key insight

A block is named by its top left corner, and that corner's place is also the place of its answer. A corner can't be in the last two rows or columns, so there are `n - 2` of each. Inside a block, one pass that remembers the largest number so far is enough. Nine looks a block is a fixed cost, so the whole job grows only with the number of blocks.

## Questions that lead there

1. Show `question`. Which nine numbers does the green 9 come from? Where does the block for the 7 start?
2. Which places can be the top left corner of a block? Why not the last two rows?
3. So how many rows and columns does the answer have?
4. You have the nine numbers of one block. What is the plainest way to get the largest? Show `sort-block`, then step through it.
5. How many of the nine sorted numbers did we use?
6. If you read the nine one by one, what is the least you must remember? Show `every-block`, then step through the first block.
7. Step into the second block. Why do the first two blocks share an answer?
8. When 7 replaces 6, why is it safe to forget the 6?
9. When the block moves down, why must `mx` start again?
10. How many looks is that for a grid of 100 by 100? Does the nine ever grow?

## Traps

- **Leaving out the corners of the block.** Ask: "Which of the nine places did you read?" Let them run `corner-max-trap`.
- **Reading two rows and two columns.** Ask what the last value of each offset is. Let them run `third-row-max-trap`.
- **Letting the largest carry over from the block before.** Ask whether the 9 is still inside the block after it moves down. Let them run `example-3`.
- **Running the corners to the last row.** Ask what the block at the last row would read. Let them run `min-size-3x3`.

## Prerequisites

- Reading a grid by row and column.
- Loops inside loops.
- Finding the largest number of a list in one pass.
