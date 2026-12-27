## Pattern

Group the cells by column minus row, sort each group in the order its side of the grid wants, and write the values back.

## Key insight

One step along a diagonal adds 1 to the row and 1 to the column, so column minus row stays the same. That one number names the diagonal, and its sign says which way to sort it: largest first at 0 or below, smallest first above 0.

## Questions that lead there

1. Show `question`. Which cells must be sorted together? Can a value ever leave its diagonal?
2. Which diagonals put the largest value first? Which group is the longest one in?
3. If you had one diagonal's values as a list, what would be left to do?
4. Take one step along a diagonal. What happens to the row, and to the column? What stays the same?
5. Show `number`, then step through it. Before each step, ask where the next diagonal starts and what its number will be.
6. What does the number tell you when it is below 0, exactly 0, or above 0?
7. Show `put-back`, then step through it. Before each step, ask which order this diagonal wants. Can writing it back change a diagonal that is already done?
8. What if the test were "below 0" instead of "0 or below"? Show `wrong-side`.
9. How long is the longest diagonal? What does sorting all of them cost?

## Traps

- **Sorting the main diagonal smallest first.** It follows the same rule as the diagonals below it. Let them run `main-diagonal-trap`.
- **Subtracting the other way round.** Row minus column names the diagonals too, but its sign is flipped. With the same test on the sign, the two sides swap orders. Let them run `counting-up`.
- **Starting only from the first row.** The diagonals that start lower down in the first column are never sorted. Let them run `three-by-three`.
- **Using one order everywhere.** Largest first on every diagonal is right only for the main one and those below it. Let them run `counting-down`.
- **Sorting numbers as text.** In JavaScript, a sort with no compare function puts 10 before 9. Let them run `five-by-five`.

## Prerequisites

- Going through a grid by row and column.
- Sorting a list in either direction.
