## Pattern

A fixed-size window that moves one step at a time, where each step changes only its two ends.

## Key insight

Neighbouring windows share all but two values. Keep one total and change it by the value that enters and the value that leaves, instead of adding the window again.

## Questions that lead there

1. For one index, which other indices must exist for its window to be full?
2. Compare the window for index 3 with the window for index 4. What is the same, and what changed?
3. What do you have to add and what do you have to take away to move from one to the next?
4. Can the total get bigger than an int can hold? What does that mean for your language?

## Traps

- **Averaging the part of a window that fits.** Ask what an index near the start should return. Let them run `truncation-trap`.
- **Losing the first full window.** Ask whether the window for index k starts at index 0 and still fits. Let them run `truncation-trap`.
- **Overflowing the total.** Ask how large a window of 22,001 values at the limit can sum to. Let them run `full-overflow`.

## Prerequisites

- Arrays and integer division.
- Keeping a running total and updating it one step at a time.
