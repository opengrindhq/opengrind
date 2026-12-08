## Pattern

A grid read along its diagonals, where the direction flips from one diagonal to the next.

## Key insight

Cells on one diagonal have the same row plus column. Along a diagonal, the row moves one step at a time, and the matrix edges only clip its ends. So each diagonal is one short loop, and only the direction of the loop needs a rule.

## Questions that lead there

1. Which cells share a diagonal, and what do they have in common?
2. How many diagonals does an m by n matrix have?
3. For one diagonal, which rows does it cover, and where do the edges cut it short?
4. What decides whether a diagonal runs up or down the rows?
5. If you walked every diagonal in the same direction, which ones would come out wrong?
6. Could you collect the cells first and reverse some of them, or read them in the right order directly?

## Traps

- **Same direction everywhere.** Ask: "What order does the third diagonal (number 2) come out in?" Let them run `wide-two-by-three`.
- **Rows and columns swapped.** Ask: "A matrix with more rows than columns, which rows does each diagonal reach?" Let them run `tall-thin`.
- **A single row or column.** Every diagonal has one cell, so the direction does not matter there. A walker that bounces off the edges can step outside the matrix here, so it needs care. Let them run `one-row`.

## Prerequisites

- Reading a two-dimensional array by row and column index.
- Simple loops with computed bounds.
