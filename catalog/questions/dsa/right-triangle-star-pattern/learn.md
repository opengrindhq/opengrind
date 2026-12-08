## Pattern

Build each part of the output from a counter that grows by one each time.

## Key insight

Row i is the star character repeated i times. The rows differ only in the count, so one loop with one counter covers every row.

## Questions that lead there

1. What does the first row look like? What does the second look like?
2. How does the count of stars change from one row to the next?
3. How many rows should the answer have for a given input?
4. Can one loop, with one counter, produce every row?
5. For an input of zero, what should come out, and does your loop still do the right thing?

## Traps

- **Stopping one row short.** Ask: which row number does the last pass of your loop produce? Let them run `one-row`.
- **Adding spaces between stars.** Ask: what does the statement say sits between two stars in a row? Let them run `two-rows`.
- **Starting the count at zero.** An empty first row is not a star row. Let them run `one-row`.

## Prerequisites

- Loops with a counter.
- Building a string from a repeated character.
