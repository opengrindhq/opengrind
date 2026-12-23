## Pattern

Binary search on a sorted list: look at the middle, then rule out a whole side.

## Key insight

If the middle value is too small, everything before it is smaller still. If it is too big, everything after it is bigger still. So one look rules out the middle and a whole side, at least half of what is left.

## Questions that lead there

1. Show `question`. How would you find the target with no cleverness at all?
2. How many looks can that take for 10,000 values?
3. Show `one-look` up to the middle. The middle is too small. What do you know about the values before it?
4. So what can you cross out after that one look? Now show the last part of `one-look`.
5. What if the middle had been too big?
6. Why look at the middle, and not at a position near one end?
7. What is left to search, and how would you search it? Show `halve`, then step through it.
8. How do you know when the target isn't in the list? Show `missing`, then step through it.
9. What if the loop stops as soon as low and high meet? Show `stops-early`, then step through it.
10. How many looks can 10,000 values take now?

## Traps

- **Checking only the middle.** Ask: "What if the target is the first value?" Let them run `first-element`.
- **Stopping one position early.** Ask: "Low and high have met. Has anyone looked at that position?" Let them run `single-hit`.
- **Keeping the middle in the range.** Ask: "Two positions are left and the middle is the first one. If low moves to mid, what changes?" Let them run `two-values-second`.

## Prerequisites

- Arrays and index arithmetic.
- Saying what is still true each time a loop starts again.
