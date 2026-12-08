## Pattern

Sorted data and a question about where a block starts and ends. Each edge can be found by halving the range.

## Key insight

In a sorted list, all copies of the target form one block. The answer is the two edges of that block. Each edge is a boundary where the values change from below the target to at least the target, or from at most the target to above it.

## Questions that lead there

1. A scan over every position works. What does the statement say about how fast the answer must be?
2. Where do the copies of the target sit in a sorted list?
3. If you could ask whether the value at one position is below the target, what would that tell you about everything to its left?
4. What is the first position whose value is not below the target? What is the first position whose value is above it?
5. How do those two positions give you the two ends of the block?
6. What should the answer be when the target is missing from the list?

## Traps

- **Stopping at the first match.** Ask: "The list is 1, 4, 4 and you found one 4. What else is true about the other copies?" Let them run `copies-in-middle`.
- **Forgetting the missing case.** Ask what the two edges look like when the target is not there at all. Let them run `gap-between-values`.
- **Off-by-one at the end.** Ask which position is the last copy when the block runs to the end of the list. Let them run `end-of-list`.

## Prerequisites

- Sorted arrays and what the sorted order promises.
- Halving a range and keeping the half that must hold the answer.
