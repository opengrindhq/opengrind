## Pattern

Rearranging a list in place by moving whole blocks of values, not single values.

## Key insight

Rotating right by k means the last k values move to the front and the rest slide back. Reversing the whole list puts those k values at the front but backwards. Reversing each of the two blocks again puts their order back. Three passes, no extra list.

## Questions that lead there

1. Shift one place, k times. How much work is that when k is near 100,000?
2. Where does the value at index `i` end up? Can you write that as one formula?
3. If you could only swap values, what would happen to the order of the last k values?
4. Suppose you flip the whole list. Where are the last k values now, and in what order?
5. What do you need to do to each of the two blocks to fix their order?
6. What should you do first with k when it's bigger than the list?

## Traps

- **Leaving k as it is.** A count larger than the list wraps round more than once, and only k mod n matters. Let them run `far-beyond-length`.
- **Writing into the list while still reading it.** A value overwritten before its old place is read is lost. Let them run `ordinary-shift`.
- **Assuming k is at most the length.** Constraints allow k up to 10^5 with a short list, so k can be more than twice the length. Let them run `double-wrap`.

## Prerequisites

- Arrays and index arithmetic, including `mod`.
- Two indices moving toward each other, to swap a range.
