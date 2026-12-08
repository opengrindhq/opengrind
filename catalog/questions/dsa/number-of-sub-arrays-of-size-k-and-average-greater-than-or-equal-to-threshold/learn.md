## Pattern

A fixed-length window that slides along an array, with a running total kept up to date.

## Key insight

Each window shares all but two numbers with the one before it. One number leaves and one arrives, so the total changes by a constant amount. The average test becomes a fixed target: the sum must reach `k × threshold`.

## Questions that lead there

1. How many runs of `k` numbers are there? How many numbers does each one add up, if you do it from scratch?
2. How can you turn "average at least the threshold" into a test that needs no division?
3. When the run moves one place to the right, which number leaves and which number arrives?
4. What should happen to the total at the very first run?
5. Does a run whose average is exactly the threshold count?

## Traps

- **Comparing the sum with the threshold.** Ask: "A run of three numbers with a sum of 6 has what average?" Let them run `sum-not-average-trap`.
- **Leaving out the equal case.** Ask: "What is the rule for the average: greater than, or greater than or equal to?" Let them run `exact-average-trap`.

## Prerequisites

- Arrays and index arithmetic.
- Running sums, and what it means for an average to meet a threshold.
