## Pattern

Two runs of fixed lengths that must not overlap. Sums of runs come quickly from prefix sums, and the best partner for a run is found by a sweep.

## Key insight

For a later run starting at position `s`, the best earlier run is the best one that ends before `s`. That best value only grows as the sweep moves right, so one pass can keep it up to date. The arrangement with the lengths swapped needs its own pass.

## Questions that lead there

1. How many pairs of runs are there, and how much work does each pair take to sum?
2. Fix the later run. Which earlier runs are allowed?
3. As the later run moves right, does the set of allowed earlier runs grow, shrink or stay the same?
4. Can you get the sum of any run in one step?
5. Does the order of the two lengths matter, and what do you have to do about it?

## Traps

- **Only one order.** Ask which length may come first. Let them run `later-first-window`.
- **Touching runs.** Ask what happens when one run ends right where the other begins. Let them run `touching-windows`.
- **Every pair.** Ask how many pairs there are for a thousand numbers, and how much each one costs to sum. Let them run `ramp-long` and compare the work with one sweep.

## Prerequisites

- Prefix sums and subarray sums.
- A single sweep that keeps a running best.
- Careful index arithmetic at the ends of an array.
