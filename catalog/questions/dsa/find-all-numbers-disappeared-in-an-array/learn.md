## Pattern

Record what appears in one pass, then ask a yes-or-no question about each candidate.

## Key insight

Searching the array for each candidate repeats the same work. One pass over the array can record every value that appears, and after that each candidate needs only one check.

## Questions that lead there

1. How many steps does it take to search the whole array for one number? How many numbers are there to search for?
2. Does the order of the values in the array matter for the answer?
3. What do you need to remember about the array after reading it once?
4. How would you use that memory to answer for each number from 1 to n?
5. What happens to the last value, n, in your memory? Is there a slot for it?

## Traps

- **Starting from 0.** The range starts at 1, not 0. Let them run `one-cell`.
- **Forgetting the ends.** Numbers below the smallest value or above the largest are easy to miss when you only look between neighbours. Let them run `leading-and-trailing`.
- **Stopping one short.** The loop must reach n itself. Let them run `last-value-missing`.

## Prerequisites

- Arrays and a single pass over them.
- Yes-or-no lookups in a table.
