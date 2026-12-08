## Pattern

Count pairs that are out of order by sorting, and count the disorder as the sort goes.

## Key insight

When two neighbouring runs are each sorted, every value taken from the right run passes all the left values still waiting. One comparison therefore counts many inversions at once.

## Questions that lead there

1. How many pairs does the brute force check for 100,000 values?
2. If the left run is sorted, what can you say about the left values after the first one that is greater than a right value?
3. When a right value is taken, how many left values is it ahead of?
4. What order do the runs have to be merged in, so that this count is always right?
5. Which way does the comparison go for equal values, and why does that matter?

## Traps

- **Only neighbours.** Ask whether an inversion must be next to its partner. Let them run `adjacent-trap`.
- **Counting equal values.** Ask whether two 2s make an inversion. Let them run `equal-trap`.
- **Counting in a 32-bit int.** Ask how many pairs there can be for 100,000 values. Let them run `max-size-descending`.

## Prerequisites

- Merge sort and the merge step.
- Counting pairs with a simple double loop, and why that gets slow.
