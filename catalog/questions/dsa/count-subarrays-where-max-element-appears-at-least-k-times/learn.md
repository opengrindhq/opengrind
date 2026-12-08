## Pattern

Count by position: track where the largest value sits, then count the starts that work for each end.

## Key insight

Only the largest value of the whole array decides whether a subarray counts. For a fixed right end, the k-th most recent copy of that value fixes how far right the start can be, so every start up to that copy works.

## Questions that lead there

1. How many subarrays are there for 100,000 numbers? Which ones could you skip?
2. Which value decides whether a subarray counts? Does that value change from one subarray to the next?
3. For a fixed right end, which copies of the largest value are inside a subarray that starts far to the left?
4. If you know where the copies are, how many starts work for each right end?
5. What do you need to store to answer that quickly?

## Traps

- **Counting starts one too few.** Ask: "If the array is 5, 5 and k is 1, how many subarrays end at the second 5?" Let them run `off-by-one-trap`.
- **Counting any repeated value.** Ask whether the 2s matter when the largest value is 9. Let them run `two-values-trap`.

## Prerequisites

- Two loops over an array, and what they cost.
- Finding the maximum of an array.
- Storing positions in a list and reading from its end.
