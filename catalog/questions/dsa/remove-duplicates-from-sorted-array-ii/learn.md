## Pattern

One pass over a sorted list, keeping a value unless it equals the one two back in the result. It is a form of two pointers: one position reads, the other marks the end of the result.

## Key insight

The list is sorted, so two kept copies of a value can only be the last two values kept. If the value two back equals the new one, the value after it does too, and the new one is extra. If it differs, two copies can't be there.

## Questions that lead there

1. Show `question`. What should come back for this list?
2. How would you tell a second copy from a third, with no cleverness at all? Show `count-all`, then step through it.
3. Look at the columns of the grid. What happens to them as the list gets longer?
4. The list is sorted. Where can the copies of one value be? What about in the new list?
5. If two copies of a value are already kept, which places in the new list do they fill?
6. The value two back equals the new one. What must the value after it be?
7. The value two back is different. Could two copies still be there?
8. So how many comparisons does one value need? Show `two-back`, then step through it.
9. What should the first two values do?
10. What goes wrong if you look only one place back? Show `one-back`, then step through it.

## Traps

- **Looking one place back.** This keeps one copy of each value. Ask: "The last value kept is an 8. Is that one copy, or two?" Let them run `dedupe-trap`.
- **Dropping every copy of a frequent value.** Ask: "A value appears four times. How many of them should stay?" Let them run `frequent-trap`.
- **Looking two back too soon.** Ask: "What is two back when only one value is kept?" Let them run `run-of-two`.
- **Looking back in the input while changing it.** Only for the in-place version. Ask: "Has the place you are reading been written over?" Let them try `example-2`.

## Prerequisites

- Lists and one pass over them.
- Reading an item counted from the end of a list, and checking first that the list is long enough.
