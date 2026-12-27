## Pattern

Two numbers in one slot: when every value is below N, a slot can keep its old value and carry its new one.

## Key insight

Adding N to a slot any number of times never changes its remainder by N. So the remainder keeps the old value safe, and the number of times N was added is the new value.

## Questions that lead there

1. Show `question`. Slot 0, the box at position 0, holds 3. Which slot does that name, and what is in it?
2. What is the simplest way to make sure no old value is lost? Show `read-the-copy`, then step through it.
3. When a slot names an earlier slot, what does arr hold there by now? What does the copy hold?
4. How much extra space does the copy take? What happens if you drop it and read from arr? Show `overwrite`, then step through it.
5. Which slots went wrong, and what do the slots they name have in common?
6. So a slot must keep its old value and take its new one. Every value is below N. If you add N to a slot, what is its remainder by N?
7. How many times should you add N, so that the slot also holds its new value? Show `both-in-one`, then step through it.
8. Slot 3 reads slot 1 after it has changed. How does it still get the old value?
9. How do you get only the new values out at the end? Show `keep-the-new`, then step through it.
10. Why can't you divide each slot during the first pass?

## Traps

- **Writing straight over a slot.** Ask: "What does slot 0 hold by the time slot 1 reads it?" Let them run `two-swap`.
- **Forgetting the remainder on the read.** Ask: "Has the slot you are reading already changed?" Let them run `two-pairs`.
- **Dividing in the first pass.** Ask: "Who else might still need this slot's old value?" Let them run `two-swap`.
- **Moving values around in loops, as if each value appeared once.** Ask: "What if two slots name the same slot?" Let them run `duplicates-mixed`.

## Prerequisites

- Reading an array by position, counting from zero.
- The remainder and the whole-number part of a division.
