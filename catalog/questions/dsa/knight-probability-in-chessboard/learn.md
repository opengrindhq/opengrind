## Pattern

Walk forward one step at a time, keeping a running total of how likely each square is.

## Key insight

The chance of standing on a square after a jump depends only on the chances after the jump before. So you can carry a whole grid of chances forward. Keep the chances, not the paths.

## Questions that lead there

1. How many jump sequences are there for 100 jumps? What does that mean for trying them all?
2. After one jump, what is the chance of standing on each square?
3. Do the valid jumps depend on where the knight is now, or on how it got there?
4. If you know the chance on every square after jump 3, what do you need for jump 4?
5. What happens to the share of chance that jumps off the board?
6. After the last jump, what do you add up?

## Traps

- **Checking only the first jump.** Ask: "Are the jumps from the next square the same ones the knight had at the start?" Let them run `five-centre-two`.
- **A bounds check one short.** Ask: "What is the last valid row index?" Let them run `two-by-two-corner`.

## Prerequisites

- Two-dimensional grids and nested loops.
- Adding up shares of a probability that split evenly.
