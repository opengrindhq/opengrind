## Pattern

Running totals, and a count of how often each total has appeared so far.

## Key insight

A stretch adds up to the goal exactly when the running total at its end is the goal more than the running total just before its start. So for each end position, you only need to know how many earlier running totals were that much smaller. A table of counts gives that in one pass.

## Questions that lead there

1. Write the brute force out loud. How many stretches are there for 30,000 elements?
2. If the running total is 7 now and the goal is 2, which earlier running totals would pair with it?
3. What should the table say before you have read any element?
4. Does a stretch that starts at the very first element need any special care?

## Traps

- **Forgetting the empty start.** Ask: "Can a stretch begin at the first position?" Let them run `lone-one`.
- **Counting every stretch up to the goal.** Ask: "Does a stretch that sums to one less count?" Let them run `trap-three-ones`.

## Prerequisites

- Running totals over an array.
- A map from a value to how often it has appeared.
- Counting stretches with a fixed endpoint, one endpoint at a time.
