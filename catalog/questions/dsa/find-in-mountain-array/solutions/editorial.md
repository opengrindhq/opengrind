## Scan from the left

Read the values from index 0 and stop at the first match. The answer is right, and on a short array it fits the call limit. On a long array it doesn't: a target near the far end takes thousands of calls, and the limit is one hundred.

## Find the peak, then search each side

Compare the value at `mid` with the value at `mid + 1`. If it rises, the highest value is to the right. If it falls, the highest value is at `mid` or to the left. Each probe halves the range, so this takes about log2 of the length steps, and each step makes two calls.

Once the peak index is known, the rising side (indices 0 to the peak) is sorted in ascending order. Run a normal binary search there. If it finds the target, that index is the smallest answer, so return it. Otherwise search the falling side (after the peak), which is sorted in descending order, so the comparison goes the other way.

On `[0, 3, 6, 9, 7, 4, 3]` with target 3, the peak search probes index 3 (9 against 7, a fall), then index 1 (3 against 6, a rise), then index 2 (6 against 9, a rise). The peak is index 3. The rising search checks index 1 first, finds 3, and returns 1 without looking at the falling side.

Time is O(log n) and space is O(1). For 10,000 values, that is about 56 calls, well under the limit of 100.
