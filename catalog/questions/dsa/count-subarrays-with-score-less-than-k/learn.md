## Pattern

Sliding window: keep the longest run that fits as its right end moves along the list, and count by its length.

## Key insight

Every value is at least 1, so a longer run has a bigger sum and a bigger length, and a higher score. A window that scores `k` or more finishes its first start for good. A window that scores below `k` settles every start inside it, so each right end adds the window's length.

## Questions that lead there

1. Show `question`. What does the run 3, 1 score, and does it count?
2. How would you count the runs with no cleverness? Show `every-run`, then step through it.
3. How many runs is that for 100,000 values?
4. Look along a row of the full grid. What do the scores do, and why? Now look down a column.
5. One run scores too much. Which other runs can you rule out without scoring them?
6. One run scores below k. Which other runs can you count without scoring them?
7. A new box makes the score too big. Which end can fix it, and what happens to the sum and the length? Show `window`, then step through it.
8. The window fits again. How many runs that count end at `right`?
9. Could `left` ever need to go back?
10. What happens when one box alone is too big? Find that step in `window`.
11. There is a loop inside a loop. How many moves does each end make in total?

## Traps

- **Counting a score equal to k.** Ask: "The pair scores 10 and k is 10. Is that below?" Let them run `equal-score-pair`.
- **Adding one for each right end.** Ask: "How many runs that count end at the last value?" Let them run `example-1`.
- **Forgetting to take the dropped value out of the sum.** Ask: "The window is shorter now. What is its sum?" Let them run `example-1`.
- **Keeping the sum in a 32-bit integer.** Ask: "How big is the sum of 100,000 values of 100,000?" Let them run `full-row` in C++ or Java.

## Prerequisites

- Walking a list with two indices.
- Keeping a running sum: add a value in, take it out.
