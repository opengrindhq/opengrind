## Sort, then look for the longest run that fits

Removing elements only matters for which values remain. Once the values are sorted, any set of values whose largest minus smallest is at most K is a run of neighbours in the sorted order. If a value between the smallest and the largest were missing, adding it back would not widen the range. So the best plan is to keep the longest run of consecutive sorted values whose span is at most K, and remove everything else. The answer is n minus that run length.

## Scan from every start

Take each starting value in turn and walk right while the gap stays at most K, counting the run. That finds the same longest run, but a long run from every start means about n squared steps in the worst case. With 100,000 values that is too slow.

## Slide one window

Keep two ends, left and right, both starting at the front. For each left end, move right forward while the gap stays at most K. Then move the left end on. Because the values are sorted, the right end never needs to move back, so the whole pass is one sweep. The pass is O(n) after the sort, which makes the whole method O(n log n) time and O(n) space for the sorted copy.

Walk through the first example, arr = [5, 1, 9, 3, 7] with K = 4. Sorted, it is [1, 3, 5, 7, 9].

| Left value | Run kept | Gap | Length |
|---|---|---|---|
| 1 | 1, 3, 5 | 4 | 3 |
| 3 | 3, 5, 7 | 4 | 3 |
| 5 | 5, 7, 9 | 4 | 3 |
| 7 | 7, 9 | 2 | 2 |
| 9 | 9 | 0 | 1 |

The longest run has 3 values, so 5 minus 3 = 2 values are removed. Removing the 1 and the 9 leaves 5, 3 and 7, whose gap is 4.
