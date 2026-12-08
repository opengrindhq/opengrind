## Pattern

Sort a copy of the values, then deal them back into alternating positions, reading each half from its largest value down.

## Key insight

Sorting puts the smallest values first. The smaller half goes to the even positions and the larger half to the odd positions. Reading each half from its largest value down sends copies of the middle value to opposite ends of the array, so they stay apart. An ascending layout can put them side by side, which breaks the zigzag.

## Questions that lead there

1. What must be true of each pair of neighbours in the answer?
2. If you sorted the values first, which ones would make good valleys (even positions) and which good peaks (odd positions)?
3. How many values are needed for the valleys, and how many for the peaks?
4. What happens to two equal values near the middle if you lay each half out from smallest to largest?
5. If each half is laid out from largest to smallest, where do the copies of the middle value end up?
6. Does a fixed layout like this need to look at the whole array more than once?

## Traps

- **Laying each half out in ascending order.** Ask what sits next to a value equal to its neighbour. Let them run `median-pair`.
- **Fixing one pass of neighbouring swaps.** Ask whether equal values can ever be swapped into place. Let them run `equal-middle`.
- **Splitting an odd length the wrong way.** Ask how many valleys an array of five has. Let them run `odd-five`.

## Prerequisites

- Sorting, and what a sorted copy of an array gives you.
- Writing to alternating indices of an array.
