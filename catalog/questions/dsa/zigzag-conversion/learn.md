## Pattern

Simulate a path that bounces between two limits, and collect what it passes through, one bucket per row.

## Key insight

The zigzag never needs to be drawn. A current row and a direction are enough, and the direction flips at the top and bottom rows. Each row's characters can be collected in the order they are visited.

## Questions that lead there

1. Write out the rows for a short example by hand. Which row does each character land in?
2. Look at the row numbers in order. What happens when you reach the top or the bottom?
3. What is the smallest state you need to know which row comes next?
4. Where should the characters for each row go while you walk the text?
5. How do you turn the rows into one string at the end?
6. What happens when there is only one row? Trace it through your code.

## Traps

- **One row.** Ask what the walk does when the top row and the bottom row are the same row. Let them run `single-row-trap`.
- **Turning too early.** Ask which row should flip the direction, and whether a row can be used twice in a row. Let them run `three-rows`.
- **Rows left over.** When there are more rows than letters, some rows stay empty. Ask what the walk does then. Let them run `more-rows-than-letters`.

## Prerequisites

- Strings, and building one from pieces.
- Lists of lists, and simple loops with a direction variable.
