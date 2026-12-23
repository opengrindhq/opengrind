## Pattern

Sort the list, fix one value, then close two pointers in on the values after it, keeping the closest sum.

## Key insight

In sorted order, a sum below the target already uses the largest partner left for the left value. Its other partners give sums no higher, so no closer, and left is finished. Above the target, right is finished in the same way.

## Questions that lead there

1. Show `question`. Which three values land close to the target here? Can a sum above the target win?
2. How do you put a number on "close"? What is the gap of a sum of 5, and of a sum of 12?
3. How would you find the closest sum with no cleverness at all? Show `every-triple`, then step through it.
4. How many triples is that for 500 values? How many does one sum settle?
5. Now sort the list and fix its first value. Show `sweep` up to its first sum. The sum is below the target, and left has the largest partner there is. Can another partner bring it closer?
6. So which triples can you cross out without adding them? What does a sum above the target rule out?
7. Step through the rest of `sweep`. How many triples were really added? When is the best compared, before the move or after it?
8. The pointers are side by side. Is there still a pair to measure? What is the last position worth fixing? Show `last-triple`, then step through it.
9. That last sum landed on the target. If it had come earlier, why could the code still return it at once?

## Traps

- **Missing the last pair.** Ask: "When the pointers are neighbours, has that pair been measured?" Let them run `last-pair-trap`.
- **Missing the last fixed value.** Ask: "Does your loop fix the third-last value?" Let them run `last-start-trap`.
- **Comparing signed differences.** Ask: "Every sum is far below the target. Which difference is the smallest number?" Let them run `target-above-all`.
- **Starting the best at zero.** Zero may not be the sum of any triple. Ask what comes back when zero is closer to the target than every real sum. Let them try `[5, 5, 5]` with a target of 1.

## Prerequisites

- Sorting a list, and what it costs.
- Two pointers moving inward from opposite ends.
- Absolute value as a distance.
