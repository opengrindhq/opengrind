## Pattern

A full pass over a grid with two nested loops, collecting every match.

## Key insight

The numbers are in no order, so one cell tells you nothing about any other. Each cell has to be read once, and reading each once is enough. The answer is the list of matches met on the way.

## Questions that lead there

1. Show `question`. What do the two numbers in each position mean, and which comes first?
2. You read the top left cell and it holds the target. What do you now know about the cell beside it?
3. Suppose you skip one cell. How could that make your answer wrong?
4. So how many cells must you read, and how many times each?
5. In what order would you go through them, so that none is skipped or read twice?
6. When a cell matches, how do you know its row and its column?
7. Show `read-all`, then step through it. What happens in the first row after the first match?
8. The middle row adds nothing. Did we need to read it?
9. Show `stop-early` and step through it. Which cell did this code never read, and why?
10. How many cells is that for 300 rows and 300 columns? Could any method read fewer?

## Traps

- **Leaving the row after its first match.** Ask: "Can the rest of this row hold another?" Let them run `one-per-row-trap`.
- **Returning as soon as one match is found.** Ask how many positions the question wants. Let them run `example-1`.
- **Writing the column before the row.** Ask them to find the cell their position names. Let them run `mixed-grid`.
- **Using the number of rows for both loops.** Ask what happens when the grid is one row high and nine columns wide. Let them run `wide-row-many`.
- **Treating a zero as an empty cell.** Zero is a number like any other, and it can be the target. Let them run `zero-grid`.

## Prerequisites

- Reading a cell of a grid by its row and column, counted from 0.
- One loop inside another.
- Adding an item to the end of a list.
