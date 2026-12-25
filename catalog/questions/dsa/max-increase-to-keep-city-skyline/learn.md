## Pattern

Work out one number for each row and each column first, then settle every cell from its two numbers.

## Key insight

A building may rise to the lower of two heights: the tallest in its row and the tallest in its column. Past either one, it would stick out in a view. Every building in a line shares that line's tallest, so each is found once and kept.

## Questions that lead there

1. Show `question`. Looking from the north, what decides how high each column looks? And looking from the east?
2. Take one building. Show `two-limits`, first stage only. Which outlines is it part of?
3. Step on. From the east, how far could it rise without being noticed?
4. Now look from the north. What goes wrong if it rises that far?
5. So how high may it go? Step to the last stage to check.
6. How would you use that rule on every building, with no cleverness? Show `scan`, then step through it.
7. Look at the blue cells over one whole row. What gets worked out again and again?
8. What could you keep, so that a building reads only two numbers? Show `cap`, then step through it.
9. If every building rises to its limit at once, why does no outline change? Look at the raised city in the last step.

## Traps

- **Looking at the row alone.** Ask: "Looking from the north, which building sets the outline in the second column?" Let them run `rows-only-trap`.
- **Looking at the column alone.** Ask the same question from the east, for the second row. Let them run `columns-only-trap`.
- **Raising everything to the tallest in the city.** Ask: "Does the tall tower stand in this building's row or column?" Let them run `global-cap-trap`.
- **Adding the limit, not the growth.** Ask how much height a building gains if it is already at its limit. Let them run `all-equal`.

## Prerequisites

- Grids as lists of rows, and nested loops.
- Finding the largest number in a row and in a column.
