## Pattern

A fixed-size sliding window: `2k + 1` values that move along a list, with a running total updated at the two ends.

## Key insight

Neighbouring windows share all but two values. When the centre moves one place, add the value that enters and take off the one that leaves. The total is right again after constant work, so one pass finds every average.

## Questions that lead there

1. Show `question`. With `k = 1`, which values does index 1 average? Which would index 0 need?
2. So which is the first index with a full window, and which is the last? What do the others return?
3. How would you find the averages with no cleverness at all? Show `every-window`, then step through it.
4. What do the orange cells mean? After the first row, how many values in each row are really new?
5. Put the windows of centres 2 and 3 side by side. Which value is only in the first? Which is only in the second?
6. You already have the total for centre 2. How do you get the total for centre 3 without adding it up again?
7. Show `slide`, then step through it. At each step, ask for the new total and its average before moving on.
8. When the centre is at `centre`, which index has just entered, and which has just left?
9. What if `2k + 1` is larger than the list?

## Traps

- **Averaging what fits.** Ask what index 0 should return when it has no value on its left. Let them run `truncation-trap`.
- **Losing the first or last full window.** Ask whether a window that starts at index 0 still fits. Let them run `truncation-trap`.
- **Taking off the wrong value.** Ask which value is in the old window and not in the new one. Let them run `decreasing-odd`.
- **Overflowing the total.** In C++ and Java, ask how large the sum of 22,001 values of 100,000 is. Let them run `full-overflow`.

## Prerequisites

- Lists, and positions counted from zero.
- Keeping a total in a loop.
- Integer division, which rounds a positive result down.
