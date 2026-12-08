## Pattern

You want the best average over runs of a minimum length. The average itself is hard to compare directly, but a yes-or-no question about a guessed average is easy to check.

## Key insight

Shift every value by a guessed average. A run then has a non-negative sum exactly when its real average reaches the guess. Checking for such a run is a sum question with a running minimum, and the guess can be narrowed by halving.

## Questions that lead there

1. How many runs of at least k entries are there, and what does each cost to add up?
2. How can running totals make the sum of any run cheap?
3. If you asked "is there a run averaging at least this value?", what would the answer tell you about the true best average?
4. Suppose every entry is reduced by the guessed value. What does a run with an average of at least the guess look like after that?
5. Which earlier running total would make the best partner for the current one, given that the run must be long enough?

## Traps

- **Only runs of exactly k.** Ask whether the statement allows a longer run, and what that means for the best average. Let them run `length-k-trap`.
- **One entry short.** Ask which run lengths the check accepts, and whether they match the statement. Let them run `one-short-trap`.

## Prerequisites

- Running totals (prefix sums) and computing a sum from two of them.
- Binary search over a range of real numbers, and why a fixed number of halvings is enough.
