## Pattern

Binary search on a rotated list with repeats: one half is always in order, and a tie that hides which one costs a single position.

## Key insight

Compare the left end with the middle. If they differ, you know which half is in order, and its two ends say whether the target can be in it. If they are equal, you can't tell. But the middle isn't the target, so the left end isn't either, and it alone can be dropped.

## Questions that lead there

1. Show `question`. What is the slowest way that surely works? Step through `scan`. How much does one failed look rule out?
2. The list was sorted, then rotated. In how many places can the values drop?
3. Cut the list at the middle. What can you say about at least one of the two halves?
4. The left end is smaller than the middle. Which half is in order? What if it is larger?
5. Once a half is in order, how do you know whether the target can be in it? Step through `halves` and ask what the blue box and the orange line mean.
6. Now values repeat. The left end, the middle and the right end are all 2, and the target is 1. Which half would you keep? Show `tie`, one stage at a time.
7. You can't pick a half. Is there any position you can be sure about? Why?
8. Step through `trim`. What did the first look rule out, and what changed at the second?
9. The target may be missing. Step through `missing`. Why can you trust the false?
10. What happens when every value is the same? How many looks does a list of 5,000 take if the target is another number?

## Traps

- **Treating a tie as an ordered left half.** Ask: "The left end equals the middle. Could there be a smaller value between them?" Let them run `duplicates-trap`.
- **Dropping the whole left half on a tie.** Ask: "Which positions have you actually read?" Let them run `duplicates-trap`.
- **Checking only the smallest and largest values.** Ask: "Does the list hold every number in between?" Let them run `range-trap`.
- **Leaving out the left end of the ordered half.** Ask: "Can the target be the very first value of that half?" Let them run `not-rotated`.
- **Stopping while one value is left.** Ask: "Has that last value been checked?" Let them run `last-slot-trap`.
- **Claiming it is always logarithmic.** Ask what one look rules out in `all-equal-miss`.

## Prerequisites

- Binary search on a sorted list, including the loop bounds.
- Comparing values with less-than and greater-than.
