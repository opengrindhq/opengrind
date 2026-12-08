## Pattern

Keep a running value and update it from the previous one, instead of recomputing it from scratch.

## Key insight

One rotation changes every weight by one, except for the element that wraps around. So the next value is the old value, plus the sum of all values, minus n times the element that moved. Each rotation then costs constant work.

## Questions that lead there

1. Write the value after one rotation in terms of the value before. Which elements change weight?
2. How much does the weight of an ordinary element change in one rotation? What does that add up to over all of them?
3. Which single element is different, and what is its weight before and after?
4. What does the update look like once you combine the two effects?
5. Do you need to keep every value, or only the largest one seen so far?

## Traps

- **Stopping after the first rotation.** Ask: "If one rotation gives a smaller value, can a later one be bigger again?" Let them run `dip-then-rise`.
- **Dropping the factor n.** Ask what the moved element's weight drops by. Let them run `two-values`.

## Prerequisites

- Weighted sums and how an index changes when an array is rotated.
- Reading a formula as a change from one step to the next.
