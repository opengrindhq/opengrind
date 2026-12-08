## Merge any two that overlap, until none do

Pick any two intervals that overlap, replace them with one interval covering both, and search again from the start. When no two intervals overlap, sort what is left and return it.

This is correct, because each merge keeps every covered point and the result cannot be merged further. But each merge restarts the search, and each search checks pairs, so the worst case is on the order of n³ steps. At the limit of 10,000 intervals it still passes, but its cost grows much faster than the sorted walk below.

## Sort by start, then walk once

Sort the intervals by their start. Now an interval can only overlap the group being built right now, because every earlier interval starts no later than it does. Keep the group as the last interval in the output. For each new interval:

- If its start is at or before the end of the last output interval, they overlap (touching counts). Raise that end to the larger of the two ends.
- Otherwise, the new interval starts a fresh group. Add it to the output.

The larger end matters. A short interval inside a long one must not shorten the group.

Take `[[5, 7], [1, 2], [2, 4], [9, 9]]`. Sorted by start, it is `[1, 2], [2, 4], [5, 7], [9, 9]`:

| Interval | Compare with last output | Output after |
|---|---|---|
| [1, 2] | nothing yet | [1, 2] |
| [2, 4] | 2 is at or before 2, so join | [1, 4] |
| [5, 7] | 5 is after 4, so new group | [1, 4], [5, 7] |
| [9, 9] | 9 is after 7, so new group | [1, 4], [5, 7], [9, 9] |

Sorting takes O(n log n) time. The walk takes O(n) more, and the output takes O(n) space.
