## Pattern

A fixed-size sliding window: a run of `k` numbers that moves along an array, with a running sum updated at its two ends and tested after every move.

## Key insight

Neighbouring runs share all but two numbers. When the run moves one place, add the one that enters and take off the one that leaves. The sum is right again after constant work, so one pass tests every run.

## Questions that lead there

1. Show `question`. How many runs of `k` numbers does this array have?
2. How would you find a matching run with no cleverness at all? Show `every-run`, then step through it.
3. What do the orange cells mean? How many numbers in each row are really new?
4. Put runs 0 and 1 side by side. Which number is only in the first? Which is only in the second?
5. You already have the sum of run 0. How do you get the sum of run 1 without adding it up again?
6. Show `slide`, then step through it. At each step, ask for the new sum before moving on.
7. The sum went past the target after the first move. Why didn't we stop there?
8. When can you return true? When is it safe to return false?
9. Which number has to enter for the last run to be tested? Where must the loop stop?

## Traps

- **The last run is never tested.** Show the last-run-missed picture and ask what happens to the orange sum at the end. Let them run `last-window`.
- **The first run is never tested.** Ask what the loop does when the whole array is one run. Let them run `single-yes`.
- **Giving up when the sum passes the target.** Ask what a negative number does to the sum. Let them run `example-3`.
- **The wrong number leaves.** The one that leaves is k places behind the one that enters. Ask for both positions on the first move. Let them run `last-window`.
- **A shorter run is accepted.** Ask how many numbers the matching run has. Let them run `whole-array-no`.
- **A run of any length is accepted.** Ask whether the code ever uses k. Let them run `length-trap`.

## Prerequisites

- Arrays, and positions counted from zero.
- Keeping a running sum in a loop.
