## Pattern

Walk the list once with a running total, and keep the highest and lowest totals seen.

## Key insight

The sum of a run is the total after its last number minus the total just before its first number. So the largest absolute sum is the biggest total minus the smallest total, with a starting zero counted among the totals.

## Questions that lead there

1. Write the brute force out loud. How many runs are there in 100,000 numbers?
2. Which runs could be the biggest in absolute value? Only the biggest positive sum, or the most negative sum too?
3. If you keep a running total, can you get the sum of any run from two of those totals?
4. Which two totals would give the largest absolute sum? Does the run have to go forward through the list?
5. What does the list look like when every number is negative? Does your idea still find the best run?

## Traps

- **Chasing only the biggest positive sum.** Ask: "What if every number is negative?" Let them run `all-negative-trap`.
- **Leaving out the starting zero.** Ask: "What is the total before the first number?" Let them run `prefix-zero-trap`.

## Prerequisites

- Loops over an array and keeping a running total.
- Absolute value, and why the sign of a run does not matter here.
