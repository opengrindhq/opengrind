## Pattern

A fixed-size sliding window: a run of `k` numbers that moves along a list, with its sum updated at the two ends.

## Key insight

An average of at least `threshold` means a sum of at least `k × threshold`, one target for every run. When the run moves one place, one number enters and one leaves. So the next sum takes one addition and one subtraction.

## Questions that lead there

1. Show `question`. How many runs of `k` numbers does this list have?
2. The run 2, 7, 6 has a sum of 15. Does it qualify? What is the smallest sum that would?
3. So what can you compare each sum with, and never divide?
4. How would you count the runs with no cleverness at all? Show `every-run`, then step through it.
5. What do the orange cells mean? How many numbers in each later row are really new?
6. Put runs 0 and 1 side by side. Which number is only in the first? Which is only in the second?
7. You already have the sum of run 0. How do you get the sum of run 1 without adding it up again?
8. Show `slide`, then step through it. At each step, ask for the new sum and whether the run counts before moving on.
9. The loop starts by moving the run. When does run 0 get tested?

## Traps

- **Comparing the sum with the threshold.** Ask: "Three numbers sum to 6. What is their average?" Let them run `sum-not-average-trap`.
- **Leaving out equal averages.** Ask whether "at least 5" includes 5. Let them run `exact-average-trap`.
- **The first run is never tested.** Ask what the loop does when k is the length of the list. Let them run `window-is-whole-array`.
- **Nothing leaves.** Ask how many numbers the sum covers after three moves. Let them run `long-run-below`.

## Prerequisites

- Lists, and positions counted from zero.
- Averages: the sum divided by how many numbers there are.
- Keeping a total in a loop.
