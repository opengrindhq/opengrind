## Pattern

Running totals, with a lookup of an earlier total that leaves a gap summing to a target.

## Key insight

The sum of a run is the total now minus the total just before it. So a run sums to `k` exactly when an earlier total equals the current total minus `k`. For the longest run, keep the earliest position of each total.

## Questions that lead there

1. Write the brute force out loud. How many runs are there in 200,000 values?
2. If you know the running total at every position, how do you get the sum of any run?
3. At one position, which earlier total would make the run ending here sum to `k`?
4. If a total shows up twice, which of its positions gives the longer run?
5. What total should you start with, before the first value?

## Traps

- **Sliding window that shrinks.** Ask: "What happens when a value is negative?" Let them run `dip-then-back`.
- **Keeping the latest position.** Ask which position gives the longer run. Let them run `repeat-after-first`.
- **Forgetting the empty start.** Ask whether a run that begins at the first value is counted. Let them run `single-match`.

## Prerequisites

- Running sums over an array.
- A map that finds a key in one step.
