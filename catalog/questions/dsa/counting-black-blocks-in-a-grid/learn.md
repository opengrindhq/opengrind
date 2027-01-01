## Pattern

Count from the few marked items, not from the many places. Each black cell adds one to a tally for every block it is in, kept in a hash map.

## Key insight

A black cell is in at most four blocks. Their top-left corners are the cell itself, or one step up, left, or both. Every block without a tally holds no black cell, so that count comes from subtraction.

## Questions that lead there

1. Show `question`. The blue cells are one block. Which other blocks contain the black cell at row 1, column 1?
2. How would you get the five counts with no cleverness at all? Show `every-block`, then step through it.
3. How many blocks does a grid of 100,000 by 100,000 have? How many of its cells can be black?
4. So what are most of those blocks holding?
5. Start from one black cell. Where can the top-left corner of a block that contains it be?
6. If every black cell adds one to each of its blocks, what does a block's number mean at the end? Show `tally-corners`, then step through it.
7. Two corners were crossed out. What was wrong with them?
8. Which blocks never got a number? How can you count them without visiting them? Show `five-counts`, then step through it.
9. Which corners are allowed at the top and left edges? Show `strict-check`, then step through it.

## Traps

- **Skipping row 0 or column 0.** Ask which corner names the only block of a 2 by 2 grid. Let them run `single-cell`.
- **No edge check at all.** A corner in the last row or column starts no block. Ask how many blocks contain the bottom-right cell. Let them run `corner-cell-3x3`.
- **Looking for the empty blocks one by one.** That visits the whole grid again. Let them run `far-corner`, which has one black cell and almost 10 billion blocks.
- **Multiplying in 32 bits.** In C++ or Java the number of blocks overflows. Let them run `far-corner`.

## Prerequisites

- Reading and writing counts in a hash map.
- Rows and columns of a grid, counted from 0.
