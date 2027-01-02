## Pattern

Cyclic shifts with a remainder: drop the full turns, then work out where each value comes from.

## Key insight

A row with n places is back where it started after n shifts. So only the remainder of k counts, and each place can be checked against the one place its value would come from.

## Questions that lead there

1. Show `question`. Which value in each row wraps around, and to which end?
2. How would you answer this by doing exactly what it says? What must you keep so you can compare at the end?
3. Show `every-round`, then step through it. Before the last step, ask what the grid will look like.
4. Why are all the rows home after that round? Would it still happen with other values?
5. What would the next round give? So with 6 places and 8 rounds, how many rounds count?
6. A row moves left by 2. Which place does the value landing on place 0 come from? What about the last place?
7. So what must be true of the values for the row to look the same? Show `one-pass`, then step through row 0.
8. Row 1 moves right. Which move to the left ends in the same arrangement? Step to the end.
9. Do you need to check the rest once one place differs?

## Traps

- **Using k without the remainder.** Ask what four shifts do to a row of three values. Let them run `wrap-trap`.
- **Accepting only full turns.** Ask whether a row can come back sooner. Let them run `two-period-rows`.
- **Not checking the places that wrap around.** Ask where the last places get their values from. Let them run `past-a-full-turn`.
- **Checking only the first row.** Each row has its own values, so every row must come back. Let them run `last-column-differs`.

## Prerequisites

- Reading a grid by row and column.
- The remainder operator, and using it to wrap an index around.
