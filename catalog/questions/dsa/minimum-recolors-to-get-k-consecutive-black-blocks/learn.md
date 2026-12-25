## Pattern

A fixed-size sliding window: `k` blocks in a row that move along the string, with a count of whites updated at the two ends.

## Key insight

A window costs as many moves as it has whites. Neighbouring windows share all but two blocks. So when the window moves one place, add 1 if a white enters and take off 1 if a white leaves. One pass compares every window.

## Questions that lead there

1. Show `question`. Pick any `k` blocks in a row. How many moves make them all black?
2. So what are we looking for, in terms of whites?
3. How many windows of `k` blocks does this row have?
4. How would you find the lowest count with no cleverness at all? Show `every-window`, then step through it.
5. What do the orange cells mean? How many blocks in each row after the first are really new?
6. Put windows 0 and 1 side by side. Which block is only in the first? Which is only in the second?
7. You already have the count for window 0. How do you get the count for window 1 without reading it all again?
8. Show `slide`, then step through it. At each step, ask for the new count before moving on.
9. When does the count stay the same? When does it go down?
10. Which block has to enter for the last window to be compared? Where must the loop stop?

## Traps

- **Nothing leaves.** Show the never-leaves picture and ask what the red cells are doing in the count. Let them run `stale-count-trap`.
- **The last window is skipped.** Ask which window is the last one, and whether the loop reaches it. Let them run `window-at-end`.
- **Only the first window is counted.** Ask whether the best window could be in the middle. Let them run `middle-run`.
- **The fewest starts at 0.** Ask what count could ever be lower than 0. Let them run `whole-row`.

## Prerequisites

- Strings, and positions counted from zero.
- Keeping a running count in a loop.
