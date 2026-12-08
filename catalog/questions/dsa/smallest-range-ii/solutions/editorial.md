## Try every cut, rescanning each time

Sort the values. Any choice of directions can be described by a cut: values up to some point go up by `k`, the rest go down. Also include no cut at all, where every value moves the same way; that gives the original spread.

For each cut, rebuild the moved values and scan them for the lowest and highest. This is correct, but every cut rescans all `n` values, so the time is O(n²) with O(n) space for the moved values. At 10,000 values that is about 10⁸ steps.

## Sort, then check each cut in one pass

Sort the values and walk the cuts from left to right. For any cut, only two values can set the lowest result: the first value moved up, or the value just above the cut moved down. Only two can set the highest: the value just below the cut moved up, or the last value moved down. Each cut therefore costs constant time, and the whole scan is O(n) after sorting.

Total time is O(n log n) for the sort, and O(n) space for the sorted copy.

Walkthrough on the first example, `nums = [4, 8, 2, 9]` with `k = 3`. Sorted, the values are `[2, 4, 8, 9]`.

- No cut: 9 − 2 = 7.
- Cut after 2: the 2 goes up to 5, and 4, 8, 9 go down to 1, 5, 6. Spread 6 − 1 = 5.
- Cut after 4: 2 and 4 go up to 5 and 7, and 8 and 9 go down to 5 and 6. Spread 7 − 5 = 2.
- Cut after 8: 2, 4, 8 go up to 5, 7, 11, and 9 goes down to 6. Spread 11 − 5 = 6.

The best is 2.
