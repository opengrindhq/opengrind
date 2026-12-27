## Pattern

Sort a copy of one list, then use binary search on it for each target in the other. Each search finds the closest value. One pass keeps the biggest improvement.

## Key insight

A change touches one gap, so the answer is the total minus the biggest saving at any one position. A position saves the most by copying the value closest to its target. With the values in order, that is the one just below the target, or the one at or just above it.

## Questions that lead there

1. Show `question`. What do the gaps add up to with no change at all?
2. If you change one position, what happens to the other gaps?
3. So what do you need to know about each position? Show `every-copy`, then step through it.
4. Each row tries the value already there too. What does that take care of?
5. How many gaps is that for 100,000 positions?
6. In a full row, which value of `nums1` left the smallest gap? How would you describe it?
7. Say a target is 8, and `nums1` holds 3, 7, 11 and 14. Could 3 or 14 ever be the closest?
8. So if the values stand in order, which ones are worth measuring? Show `neighbours`, then step through it.
9. The widest gap in that example is 14. Why isn't it the one to change?
10. How do we find where a target falls without walking past every value? Show `search`, then step through it.
11. The middle value is at or above the target. Why do we keep its place? And why not when it is below?

## Traps

- **Changing the widest gap.** Ask how much each position saves, not how wide its gap is. Let them run `example-4`.
- **Looking only above the target.** Ask which value is closest to 3 when the values are 1 and 2. Let them run `predecessor-trap`.
- **Looking only below the target.** Ask what a target of 1 can copy when nothing is smaller. Let them run `wide-gaps-pair`.
- **Reading past the end.** Ask where the search ends when a target is above every value, and what is stored there. Let them run `example-3`.
- **Searching the list before sorting it.** Ask how one look could rule out a whole side when the values are in no order. Let them run `bigger-trap`.
- **Taking the modulo before the saving comes off.** Ask what happens when the remainder is smaller than the saving. Let them run `total-just-over-modulus`.

## Prerequisites

- Sorting a list, and what it costs.
- Absolute difference as a distance on a number line.
- A loop that ends when two positions meet.
