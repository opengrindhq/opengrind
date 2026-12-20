## Pattern

Turn a grid in place by finding cells that only trade places with each other. A quarter turn moves values in closed loops of four, one loop per cell of the top side of each ring, ring by ring from the outside in.

## Key insight

Follow one value around a quarter turn and it comes back after four moves, through four cells no other loop uses. So one saved value is enough to turn a loop, and turning every loop once turns the whole grid without a second grid.

## Questions that lead there

1. Why can't you just write each value into its new cell? Try it on a two by two grid and see what is lost.
2. Where does the value at row r, column c end up after a quarter turn? Check it on the corners of the fourth example. Show `question`.
3. Could two simpler moves that only swap pairs make a quarter turn? Show `mirror` and step through it: after the swaps, what does each row hold, and why does reversing it finish the job?
4. The flips move most values twice. Follow the top-left corner around. How many moves until it is back, and which cells does it pass through?
5. Does any other loop share one of those four cells? Which value must you save before the moves, and why only one?
6. Which loops make up the outer ring, and why does the walk along its top side stop one cell short? Show `rings` and step through it, watching the goal turn green.
7. What is left once the outer ring is turned, and what happens to the centre of an odd grid?

## Traps

- **Turning only one quarter.** Ask: "What happens to the middle row when the grid has an odd size?" Show the quarters picture and step to the end. Let them run `odd-middle`.
- **Swapping every pair.** In the flips, a swap loop over every column swaps each pair twice and changes nothing. Ask where the inner loop should start, then let them run `example-2`.

## Prerequisites

- Nested loops over rows and columns.
- Swapping values with a temporary variable.
- Reading a grid by its row and column numbers.
