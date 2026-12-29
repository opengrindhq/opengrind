## Pattern

A fixed-size sliding window: a group of `k` values that moves along an array, with its sum updated at the two ends.

## Key insight

Neighbouring groups share all but two values. When the group moves one place, add the value that enters and subtract the one that leaves. The sum is right again after constant work, so one pass compares every group.

## Questions that lead there

1. Show `question`. How many groups of `k` values does this array have?
2. How would you find the smallest sum with no cleverness at all? Show `every-group`, then step through it.
3. What do the orange cells mean? How many values in each row are really new?
4. Put groups 0 and 1 side by side. Which value is only in the first? Which is only in the second?
5. You already have the sum of group 0. How do you get the sum of group 1 without adding it up again?
6. Show `slide`, then step through it. At each step, ask for the new sum before moving on.
7. What happens to the sum when a negative value leaves?
8. One sum is smaller than all before it. Can you stop there? Why not?
9. Which value has to enter for the last group to be compared? Where must the loop stop?

## Traps

- **The last group is skipped.** Show the stops-early picture and ask what the question mark should be. Let them run `min-last-window`.
- **The smallest sum starts at 0.** Ask what happens when every group sums to more than 0. Let them run `increasing`.
- **The wrong value is taken off.** Ask which position the leaving value is at when the value at position i enters. Let them run `min-first-window`.
- **The sum overflows.** In C++ and Java, ask how low the sum of 100,000 values can go. Let them run `all-negative-large`.

## Prerequisites

- Arrays, and positions counted from zero.
- Keeping a running sum in a loop.
