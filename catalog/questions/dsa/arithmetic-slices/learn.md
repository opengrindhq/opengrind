## Pattern

Dynamic programming over where a part ends: the count for each end comes from the count for the end before it.

## Key insight

When a value keeps the gap, every arithmetic part that ended at the previous value stretches to take it in, and the last three values make one new part. So the count of parts ending here is one more than before. When the gap changes, that count is 0.

## Questions that lead there

1. Show `question`. What is the shortest part that can count, and which gaps must match in it?
2. How would you count the parts with no cleverness? Show `every-part`, then step through it.
3. Which work gets repeated for two parts with the same start?
4. Once one value breaks the gap, why is there no point stretching further? Show `stretch`, then step through it.
5. Now read the grid by column: fix where a part ends. A new value keeps the gap. What happens to the parts that ended one step ago?
6. Is there also a part that ends here and wasn't there before, in any form?
7. So how does the count of parts ending here change? Show `ending-here`, then step through it up to the 30.
8. The 31 arrives, and the gap changes. Can any part of three or more values end here?
9. How do you get the answer from these counts, and how many of them must you keep?

## Traps

- **Counting each stretch once.** Ask how many parts fit inside a stretch of five values. Let them run `long-run`.
- **Never going back to 0.** Ask which earlier values can share a part with the first value after the gap changes. Let them run `gap-changes`.
- **Adding one instead of the whole count.** Ask how many parts end at the fourth equal value. Let them run `zero-run`.
- **Reading three values too soon.** Ask what the code looks at when there are only two values, or one. Let them run `two-values` and `single-value`.

## Prerequisites

- Arrays, and subarrays as parts with nothing skipped.
- Keeping a total while moving along an array.
