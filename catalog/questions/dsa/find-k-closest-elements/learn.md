## Pattern

A block of neighbours in a sorted list. The answer is one run of `k` values, so search for where that run starts instead of choosing values one at a time.

## Key insight

Compare two values that bracket a run: its first value and the value just past its end. The farther of the two tells you which way the run must move. Each comparison throws away half of the possible starts.

## Questions that lead there

1. How many runs of `k` neighbours are there, and must the answer be one of them?
2. Which values can the answer hold at its two ends?
3. Take a run starting at index `i`. Compare its first value with the value just past its end. What does the result say about runs starting before `i`? And after `i`?
4. Does that comparison still work when `x` is below every value or above every value?
5. So what can you search over, and how many steps does that take?

## Traps

- **Ties.** When two values are the same distance from the target, the smaller one is the nearer. Ask which of the two should stay. Let them run `tie-equal-distance`.
- **Looking to one side of the target.** Ask where the nearest values sit compared with where the target would be inserted. Let them run `one-sided-miss`.

## Prerequisites

- Binary search on a sorted array, including the lower and upper bounds of the search.
- Distance on a number line, and what absolute value means.
