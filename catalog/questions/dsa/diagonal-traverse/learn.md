## Pattern

A grid read along its diagonals, one short loop for each, with the direction flipping from one diagonal to the next.

## Key insight

Row + column is the same for every cell on a diagonal, so that sum numbers the diagonals. On diagonal `d`, row `r` has its cell at column `d − r`. The edges of the grid give the first and last row, and whether `d` is odd or even gives the direction.

## Questions that lead there

1. Show `question`. Which cells share a diagonal, and which way is each diagonal read?
2. Step down a row and left a column. What happens to the row number, and to the column number? What stays the same?
3. So how could each cell say which diagonal it is on, and where in it? Show `sort-keys`, then step through it.
4. Why does negating the row make an even diagonal read up?
5. What does the sort cost for `m × n` cells? Do we need it, if we know which diagonal comes next?
6. On diagonal `d`, which column does row `r` use?
7. When is that column off the grid? What does that say about the first row, and about the last one?
8. Show `walk`, then step through it. Stop where `top` first moves off row 0. Which edge did that?
9. What goes wrong if every diagonal is read down? Show `one-way`.
10. What goes wrong if the last row is worked out from the number of columns? Show `wrong-edge`.
11. How many diagonals are there, and how many times is each cell read?

## Traps

- **The same direction on every diagonal.** Ask: "Which order does diagonal 2 come out in?" Let them run `wide-two-by-three`.
- **Rows and columns swapped in the last row.** Ask: "Is a row capped by the number of rows or of columns?" Let them run `tall-thin`.
- **The flip on the wrong diagonals.** Reading odd ones up and even ones down turns every diagonal round. Let them run `mixed-2x2`.
- **No cap at the top.** If the first row is always 0, a later diagonal asks for a column past the last one. Let them run `one-column`.

## Prerequisites

- Reading a two-dimensional array by row and column.
- Loops that count up or down between two computed ends.
