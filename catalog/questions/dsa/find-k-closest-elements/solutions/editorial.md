## Sort by distance

Sort the values by how far each one is from `x`, breaking ties by the value itself. Keep the first `k`, then sort them ascending. This is correct, and with at most 10,000 values it is fast enough: O(n log n) time, O(n) space.

## Drop from the ends

The farthest value in the list is always one of the two ends. Drop the farther end, and repeat until `k` values remain. On a tie, drop the larger end, so the smaller value stays. O(n) time, O(1) space.

## Binary search for where the window starts

The answer is always `k` neighbours in a row, so it is enough to find the start of that run. Look at a middle start `mid`. Compare the distance of `arr[mid]` with the distance of `arr[mid + k]`, the value just past the run. If `arr[mid]` is farther, the run starts later. Otherwise it starts at `mid` or earlier. Each comparison throws away half of the possible starts.

Take `arr = [2, 4, 6, 8, 10]`, `k = 3`, `x = 7`. The run can start at 0, 1 or 2. Start with `lo = 0`, `hi = 2`:

| lo | hi | mid | distance of arr[mid] | distance of arr[mid + 3] | move |
|---|---|---|---|---|---|
| 0 | 2 | 1 | 3 (value 4) | 3 (value 10) | equal, so hi = 1 |
| 0 | 1 | 0 | 5 (value 2) | 1 (value 8) | arr[mid] is farther, lo = 1 |

Now `lo = hi = 1`, and the answer is `arr[1:4] = [4, 6, 8]`.

This takes O(log n) comparisons to find the run, then O(k) to copy it out.
