## Pattern

Take the largest value of each row and of each column in one pass over a square grid.

## Key insight

Towers in one row stand behind each other, and all their shadows start at the ground. So they share one strip, as high as the tallest of them. Columns work the same way from the side.

## Questions that lead there

1. Show `question`. Pick one tower. Where does it show up in each of the three shadows?
2. Start with the light from above. Does a taller tower make that shadow bigger? So how do you count it?
3. Now the front. How would you work out one row's strip? If they say "add the heights", show `stacked-towers`, then step through it.
4. In that picture, which squares can no tower reach? What did adding assume about where the second tower stands?
5. Show `one-strip`, then step through it. Before each step, ask: will this tower make the strip higher?
6. What happens when a tower is lower than the strip? What if it is exactly as high?
7. So what one number do you need from each row? And from each column, for the side?
8. Can one pass of the loop handle a row and a column? Which cell do you read for each? Show `three-shadows`, then step through it.
9. How many times is each cell read, and what do you have to remember between passes?

## Traps

- **Adding every tower in a row.** Ask: "Is the second tower on top of the first, or behind it?" Let them run `four-by-four-block`.
- **Reading the row for both walls.** Ask: "If all the towers stand in one row, do the front and the side look the same?" Let them run `wide-row-only`.
- **Keeping the tallest from the last row.** The two maxima must start again from zero in each pass. Ask: "What strip does an empty row cast after a row with a tall tower?" Let them run `corner-tower-nine`.
- **Counting empty cells from above.** Ask: "Does a cell with no cubes block the light?" Let them run `empty-two-by-two`.

## Prerequisites

- Grids as lists of rows, and nested loops.
- Finding the largest number in a list with one pass.
