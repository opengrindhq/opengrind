## Pattern

Mirror symmetry in a grid: find the cells that can trade places, then make the best choice in each group on its own.

## Key insight

A spot of the top-left block can only ever hold one of four mirrored values. Four flips can bring in any of them without changing another spot of the block. So each spot takes its largest value, and the answer is the sum.

## Questions that lead there

1. Show `question`. What does reversing a row do to the block's sum?
2. How many ways are there to choose which rows and columns to flip? Could we try them all?
3. Pick the top-left spot. If a value moves by a row flip, what about its position stays the same? And by a column flip?
4. So which cells could send a value to that spot? Show `scan`, then step through it.
5. How many cells fit each time, and how many did we check?
6. Two spots of the block share a row. Could giving one its best value spoil the other?
7. Show `four-flips` at the start. What happens to the middle of a row that is flipped twice? Now show each flip.
8. Which cells changed in the end, and how many of them are in the block?
9. What does that let you do for every spot? Show `four-cells`, then step through it.
10. Does the code need to flip anything?

## Traps

- **Using only row flips.** Ask whether a value in the bottom row can ever reach the top row. Let them run `row-flip-trap`.
- **Deciding each row, then each column, by its larger half.** Ask which value in row 1 they still want. Let them run `example-1`: this gives 31, not 34.
- **Missing the diagonally opposite cell.** It takes a row flip and a column flip to get there. Let them run `bottom-right-corner`.
- **Looping over the full side instead of half.** Every group of four is then counted four times. Let them run `example-2`.
- **Mirroring with `size - i`.** At index 0 that is one past the end. Ask for the last valid index.

## Prerequisites

- Reading a grid by row and column index.
- The mirror of an index: `size - 1 - i`.
