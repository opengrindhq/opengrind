## Pattern

Scan once from the left and decide, at each position, whether a cut is safe there.

## Key insight

The values are exactly 0 to n - 1, each used once. So the first few values form the right set only when their largest value is the last position's index. Such a cut is always safe.

## Questions that lead there

1. Write down the test for one cut on its own. What must be true of the values to the left of it?
2. If the left part must hold exactly 0 to k - 1, what is the largest value it can contain?
3. Does a value sitting in its own position tell you anything about whether a cut is safe?
4. Can you check every position in one pass, keeping only one number as you go?

## Traps

- **Counting fixed points.** A value in its own place is not needed for a cut. Let them run `fixed-point-trap`.
- **Missing the cuts in a sorted list.** Ask how many cuts a list that is already sorted allows. Let them run `sorted-ten`.
- **Losing the last piece.** Ask what happens after the final cut. Let them run `zero-first`.

## Prerequisites

- Arrays and a single pass over them.
- Sorting, and what it means for a piece to be sorted into place.
