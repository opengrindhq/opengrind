## Pattern

A count check, then a re-shaping of a flat list into rows of equal length.

## Key insight

Row i of the grid is the piece of the list that starts at position i times n. Once the counts agree, the rows are just consecutive pieces of the list.

## Questions that lead there

1. How many cells does an m by n grid have? How many elements are there?
2. What should happen when the two counts differ?
3. Which element goes first in the top row, and which one starts the second row?
4. If you know the row number, how do you find where that row starts in the list?
5. What does the last element of a row have to do with the length of the row?

## Traps

- **Taking just enough.** Ask: "What happens to the extra element in the list?" Let them run `extra-element`.
- **Filling down the columns.** Ask which values belong in the top row. Let them run `square-grid`.
- **Off-by-one at the row end.** Ask how many elements are in the top row, and where the next row starts. Let them run `two-by-four`.

## Prerequisites

- Lists and slicing by position.
- Building a list of lists.
