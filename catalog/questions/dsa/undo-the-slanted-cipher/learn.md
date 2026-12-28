## Pattern

Simulation: follow the path the writer took, one cell at a time, and turn each row and column into a position in the string.

## Key insight

The string is the grid, one row after another. A cell at some row and column sits at `row × cols + col`. So the diagonals can be read straight from the string, in the order they were written. Any filler comes out after the text, at the end.

## Questions that lead there

1. Show `question`. How was the text turned into the string we are given?
2. Which cell of the grid holds the first character of the text? Which one holds the second?
3. We only get the string and the number of rows. How many columns does the grid have?
4. Show `cut-into-rows` up to the rows. Pick a cell: how many characters come before it in the string? Then show the cell.
5. From one cell of a diagonal, where is the next one? When does the diagonal end?
6. Where does the next diagonal start? Show `walk`, then step through it. Before each step, ask for the position.
7. At the space in the last column, can we tell yet whether it belongs to the text?
8. When every diagonal is read, which spaces can go, and why is that safe? Show the last step of `walk`.
9. What would the answer be if we kept them? Show `kept-filler`, then step through it.

## Traps

- **Keeping the filler.** The unused cells come back as spaces at the end. Ask what the last diagonal holds. Let them run `trailing-filler-two-rows`.
- **Multiplying by the number of rows.** A row is as long as the number of columns. On a square grid the slip goes unseen. Ask how many characters one whole row takes. Let them run `stack-two-rows`.
- **Running past the right-hand edge.** Checking only that the position is inside the string isn't enough. The walk wraps into the next row and picks up extra spaces. Let them run `short-text-many-rows`.
- **Removing every space.** Spaces inside the text belong to it, even two in a row. Let them run `double-space-inside`.
- **Trimming both ends.** The text may start with a space, and that one must stay. Let them run `tall-grid-random`.

## Prerequisites

- Reading a character of a string by its position.
- Rows and columns of a grid, counted from 0.
- Whole-number division.
