## Pattern

Turn every condition into a range for one unknown, then intersect the ranges.

## Key insight

A copy is decided by its first entry, and every other entry is that value plus a fixed shift. Take the shift off a pair and it becomes a range for the first entry. The values that lie in all of those ranges are the copies.

## Questions that lead there

1. Show `question`. Can you fill in one copy that works? Now can you give another?
2. If the copy starts one higher, what happens to its other entries?
3. So how many choices are there in a copy? How would you count the copies with no cleverness? Show `slide-copy`, then step through it.
4. Look at the last row of `slide-copy`. Where do the values that work sit?
5. How long does that take when the first pair is 1 to a billion?
6. In the third example, entry 1 is always 2 more than the first entry. If entry 1 must be 4 to 10, what must the first entry be?
7. What if an entry is always 1 less than the first? Which way does its pair move?
8. Every pair now gives a range for the same number. What must be true of a first entry that works? Show `move-pairs`, then step through it.
9. Which two numbers do you need to keep as you go? How many values do they hold between them?
10. What if the ranges share nothing? Show `none-left`, then step through it.

## Traps

- **Comparing the pairs as they are given.** Ask: "Those pairs limit different entries. Can you compare them yet?" Let them run `wide-gap-trap`.
- **Shifting by the last step only.** Ask how far entry 3 is from the first entry, not from entry 2. Let them run `steps-up`.
- **Adding the shift instead of taking it off.** Ask: "Entry 1 is 2 more than the first. If entry 1 is 4, what is the first?" Let them run `tight-fit`.
- **Forgetting the + 1.** Ask how many values run from 4 to 6. Let them run `pair-only`.
- **Returning a negative count.** Ask what high minus low plus 1 gives when low has passed high. Let them run `pair-no-room`.

## Prerequisites

- One pass over a list, keeping a running largest and smallest.
- Counting the integers in a range with both ends included.
