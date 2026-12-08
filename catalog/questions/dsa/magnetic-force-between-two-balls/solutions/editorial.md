## Try every gap in turn

Sort the baskets. For a gap `d`, place the first ball in the leftmost basket, then keep taking each basket that is at least `d` from the last ball placed. If that gives `m` balls, the gap fits. Try every gap from 1 up to the full spread, and keep the largest one that fits.

The check is correct for each gap, so this is correct. But the spread can be a billion, so this is O(n log n + D · n) time, where D is the spread, and O(n) space for the sorted copy.

## Binary search the gap

If `m` balls fit with every gap at least `d`, they also fit with a smaller gap. So the answer sits at a clear edge: every gap up to it fits, and every gap above it does not. A binary search finds that edge.

Walk through `position = [6, 2, 9, 1]` with `m = 2`. Sorted, the baskets are 1, 2, 6, 9. The range of gaps is 1 to 8.

| Low | High | Try | Fits? | New range |
|---|---|---|---|---|
| 1 | 8 | 5 | yes: 1, then 6 | 5 to 8 |
| 5 | 8 | 7 | yes: 1, then 9 | 7 to 8 |
| 7 | 8 | 8 | yes: 1, then 9 | 8 to 8 |

The range is down to one value, so the answer is 8.

The sort costs O(n log n). Each check is O(n), and the range has about log D values to try, so the whole thing is O(n log n + n log D) time and O(n) space.
