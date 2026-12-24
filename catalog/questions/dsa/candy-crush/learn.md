## Pattern

Simulation: follow the rules of a round exactly, and repeat the round until it changes nothing.

## Key insight

A round has separate parts. Mark every line first, while the board stays as it is. Then clear all the marks together, and only then let the columns fall.

## Questions that lead there

1. Show `question`. Which candies on the left clear, and why does the 5 end up on the bottom row?
2. What would the simplest code do when it finds a line? Show `one-by-one`, then step through it.
3. Which two candies were left behind, and which line were they in at the start?
4. So what has to be finished before any candy is cleared? Where could you keep the marks?
5. Standing on one cell, which other cells do you need to look at to find a line? Show `mark-lines`, then step through it.
6. Do you ever need to look left or up? What about a line of four?
7. The marked cells are empty now. How would you settle one column? Show `settle`, then step through it.
8. Could a candy that fell be part of a new line? Show `rounds`, then step through it.
9. How do you know when to stop?
10. At least how many candies does each round remove? So how many rounds can there be?

## Traps

- **Clearing one line at a time.** Ask: "If you clear the top row first, what is left of the column?" Let them run `l-shape`.
- **Looking only across the rows.** Ask: "Does a line have to run side to side?" Let them run `vertical-triple`.
- **Stopping after one round.** Ask: "After the candies fall, can anything line up?" Let them run `cascade`.
- **Treating empty cells as candies.** Ask: "Are three empty cells in a row a line?" Let them run `example-1`: without the check, the code never stops.

## Prerequisites

- Nested loops over a two-dimensional array.
- Copying an array before changing it.
- Keeping an order while moving items to one end of a list.
