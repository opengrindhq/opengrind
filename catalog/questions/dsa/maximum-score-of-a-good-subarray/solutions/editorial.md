## Try every window

For each start `i` up to `k`, and each end `j` from `k` on, the window `i..j` is good. Track the smallest value as `j` moves right, multiply by the length, and keep the largest score.

This is correct, but there can be about 100,000 choices for each side. That's up to 2.5 billion windows: O(n²) time, O(1) space.

## Widen toward the taller neighbour

Start with the window that holds only position `k`. Each step, add the neighbour that is larger, left or right. Keep the smallest value seen so far, since every value added lowers it or leaves it alone. After each step, record the score.

Why this finds the best window: for any threshold `t`, the best window whose values are all at least `t` is the widest one that stays above `t` around `k`. Widening toward the larger neighbour passes through each of those widest windows, one per threshold, so the best score is among the steps. A smaller neighbour is not a reason to stop: the other side may still hold a tall stretch.

Take `nums = [2, 7, 3, 6]` with `k = 1`. The window starts as `[1, 1]`, holding only 7:

| Window | Added | Smallest | Score |
|---|---|---|---|
| [1, 1] | start | 7 | 7 × 1 = 7 |
| [1, 2] | right, 3 (beats left 2) | 3 | 3 × 2 = 6 |
| [1, 3] | right, 6 (left 2 is smaller) | 3 | 3 × 3 = 9 |
| [0, 3] | left, 2 (only side left) | 2 | 2 × 4 = 8 |

The best score is 9, from window [1, 3].

O(n) time, O(1) space: each index is added once.
