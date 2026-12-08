## Pattern

Two indices start at opposite ends of the list and move toward each other, swapping as they go.

## Key insight

Reversing swaps each value with its mirror image across the middle. Doing that for the outer pair, then the next pair in, reaches every value exactly once. The middle value of an odd-length list needs no move.

## Questions that lead there

1. Where should the first value end up? Where is the last value now?
2. After those two trade places, which values are still out of place?
3. In a list of six values, which position mirrors position 1?
4. When do you stop? What happens to the middle value of an odd-length list?
5. Could you do this without a second list? What would you have to keep track of?

## Traps

- **Going one step too far.** Ask: "What does your loop do to the middle pair of an even-length list?" Let them run `even-length-trap`.
- **Sorting instead of reversing.** Ask whether the answer depends on the values or only on where they sit. Let them run `unsorted-trap`.

## Prerequisites

- Arrays and index arithmetic.
- Swapping two values without a third list.
