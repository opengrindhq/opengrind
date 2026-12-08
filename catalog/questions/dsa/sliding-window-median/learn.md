## Pattern

A window that moves one place at a time, where each answer depends on the sorted order of the numbers inside it.

## Key insight

Only one number enters and one leaves per move, so the sorted order can be kept up to date instead of rebuilt. Splitting the window into two halves puts the median at a heap top, where it can be read in constant time.

## Questions that lead there

1. Sort the first window by hand. Then sort the second. How many numbers differ?
2. If you sorted every window from scratch, how many sorts would a list of 100,000 numbers need?
3. When a window has an odd count, where is its median? When it has an even count, where are the two middle values?
4. What would it take to keep the smaller half and the larger half apart, so both middles are always easy to reach?
5. When a number leaves the window, where might it be sitting in your structure? Must you remove it right away?

## Traps

- **Taking one middle value.** Ask: "What is the median of 2, 4, 6, 8?" Let them run `even-window-mean`.
- **Keeping a number that has left.** Ask: "The window moved on. Should the old value still count?" Let them run `leaving-value`.
- **Repeated values.** Ask: "If two copies of a value are in the window, what happens when one copy leaves?" Let them run `repeated-values`.

## Prerequisites

- Sorting and binary search.
- Heaps: adding, removing the top, and reading the top in logarithmic time.
- Sliding a fixed-size window across an array.
