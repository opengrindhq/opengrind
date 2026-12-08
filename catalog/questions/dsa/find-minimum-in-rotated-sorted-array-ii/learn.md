## Pattern

A binary search on a range that always still holds the answer, with one extra step for repeated values.

## Key insight

Comparing the middle with the last value tells you which side the drop is on. If the middle is smaller, the minimum is at the middle or to its left. If it is bigger, the minimum is to its right. When the two are equal, the drop could be on either side, but the middle holds the same value as the last one, so dropping the last value never loses the minimum. Drop it and check again. That repeat step is what makes repeated values slow only in the worst case.

## Questions that lead there

1. If the list had no rotation, where would the smallest value be?
2. If the middle is bigger than the last value, what does that say about where the drop is?
3. If the middle is smaller than the last value, which part of the list can you discard?
4. When the middle equals the last value, can the drop be to the right of the middle?
5. If you remove the last value when the two are equal, do you ever lose the minimum?
6. How many steps can a list of many equal values force, and why?

## Traps

- **Treating an equal middle as the left side.** Ask: "If the middle equals the last value, can the drop still be to its right?" Let them run `hidden-min-among-equals`.
- **Returning the first value.** Ask: "Where does the smallest value sit after the rotation?" Let them run `two-drop`.

## Prerequisites

- Binary search on a sorted list, and how to keep a range that holds the answer.
- Why repeated values can hide the place where a sorted list turns.
