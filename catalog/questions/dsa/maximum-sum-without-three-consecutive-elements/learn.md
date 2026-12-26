## Pattern

Dynamic programming over a list: keep one best sum for each way the choices so far can end, and update them all for each element.

## Key insight

A run is the taken elements that stand side by side at the end. The next move depends only on the run, which is none, one or two. So keep the best sum for each run, and forget the rest.

## Questions that lead there

1. Show `question`. Which elements would you take here, and which one do you give up?
2. How many ways are there to take or skip each of 10,000 elements?
3. What if we never take two neighbours? Show `pairs`, then step through it. Which pair does that rule miss?
4. You have decided about every element so far. What must you know before you may take the next one?
5. How long can a run be?
6. Show `endings` up to the eight choices. Why can the crossed-out choice never be repaired? Step on to it.
7. Two choices end with the same run, and one has the larger sum. Do you need both? Show the last two stages.
8. After which runs may you skip the next element? After which may you take it?
9. Show `scan`, then step through it. What happens to the red sum at each step?
10. Why is the answer the largest of the three sums, and not always `two`?

## Traps

- **Forbidding every pair.** Let them run `house-robber-trap`. It gives 6, and the answer is 10. Ask whether two neighbours may both be taken.
- **Overwriting the skip sum too early.** Let them run `small-three`. If taking an element adds to the new skip sum, not the old one, it gives 9, the whole list. The answer is 7.
- **Skipping only after a run of two.** Let them run `zigzag`. It gives 32, and the answer is 40. Ask whether a run has to reach two before it may end.
- **Returning only the sum for a run of two.** Let them run `single-item`. No run of two is possible there, and the answer is 7.

## Prerequisites

- One pass over a list with a running best.
- Updating several variables at once from their old values.
