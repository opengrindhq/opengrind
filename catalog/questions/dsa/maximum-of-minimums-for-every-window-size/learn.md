## Pattern

For each value, find the widest stretch where it is the smallest, then record the best value for each stretch length.

## Key insight

If a value is the smallest in a window of length k, it is also the smallest in a shorter window of every length down to 1, as long as that window still contains it. So each value only needs its widest stretch, and the answers for shorter lengths can be carried down from the longer ones.

## Questions that lead there

1. Pick one value. Over how many window sizes can it be the smallest?
2. Where does the window containing it have to stop on each side?
3. If a value fits a window of length 5, which shorter windows does it also fit?
4. So what must the answer for size 4 be, compared with size 5?
5. How do you find each value's boundaries in one pass?

## Traps

- **Starting the answers at zero.** Negative values make the true answer smaller than zero. Let them run `negative-run`.
- **Keeping only the exact widest length.** Sizes that no value reaches exactly stay empty. Let them run `dip-trap`.
- **Looking only to the left.** The window of a small value also reaches to the right. Let them run `dip-trap`.
- **Equal values.** Stopping a window at an equal neighbour on both sides cuts the windows of repeated values short, and the longest sizes stay empty. Let them run `repeat-dips`.

## Prerequisites

- Arrays and a single left-to-right pass.
- Sliding windows and what a window's minimum means.
- Stacks, at least for keeping the last unpopped element.
