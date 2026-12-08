## Check every run

Pick a start, then extend the run one value at a time, keeping its smallest and largest value. The moment the span passes 2, stop: every longer run from that start also fails. Add up the runs that pass.

This is correct, but with 100,000 values there can be about 5 billion runs. The check is O(n²) time and O(1) space. It is only comfortable for short lists.

## Sliding window with two deques

Walk a right edge across the list, and keep a left edge that only moves right. The window holds the runs that end at the right edge and start at or after the left edge. If the window is valid, every run inside it is valid too, so the valid starts for each right edge form one block that ends there. Each right edge adds the window's length to the total.

To tell whether the window is still valid, we need its largest and smallest values. Two deques give them quickly. One keeps indexes whose values fall from front to back, so its front is the largest. The other keeps indexes whose values rise, so its front is the smallest. When a value is added, entries it beats leave the back.

Take `nums = [6, 4, 3, 1, 3]`:

| Right | Value | Window | Span | Left edge | Adds |
|---|---|---|---|---|---|
| 0 | 6 | [6] | 0 | 0 | 1 |
| 1 | 4 | [6, 4] | 2 | 0 | 2 |
| 2 | 3 | [6, 4, 3] | 3, too wide | 1 | 2 |
| 3 | 1 | [4, 3, 1] | 3, too wide | 2 | 2 |
| 4 | 3 | [3, 1, 3] | 2 | 2 | 3 |

The totals add to 1 + 2 + 2 + 2 + 3 = 10.

Each index enters and leaves each deque at most once, so the time is O(n). The deques can hold up to n indexes, so the space is O(n).
