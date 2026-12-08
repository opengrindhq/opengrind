## Check every subarray

For each start position, extend the end one element at a time. Keep the set of values seen so far. Count the subarray whenever the set has exactly `k` values, and stop once it has more than `k`. The time is O(n^2) in the worst case, and the space is O(n). With 2 * 10^4 elements that is about 2 * 10^8 steps, which is too slow for the largest arrays.

## Count at most k, then subtract at most k minus one

Subarrays with exactly `k` values are those with at most `k` values, minus those with at most `k - 1` values. Each of those two counts can be done in one pass with a sliding window.

Move the right end across the array. Keep a count of how many times each value is in the window. When the window holds more than the allowed number of values, move the left end forward until it holds no more than that. For each right end, every left end inside the window gives a subarray with at most that many values. So the window's width, `right - left + 1`, is added to the total in one step.

Each pass costs O(n) time and O(n) space for the counts. The answer is the first total minus the second.

Walk through example 1, `nums = [2,2,3,4]` with `k = 2`. There are 10 subarrays in all. Two of them have three values, `[2,2,3,4]` and `[2,3,4]`, so 8 have at most two values. Five have at most one value: `[2]`, `[2]`, `[2,2]`, `[3]` and `[4]`. So the answer is 8 - 5 = 3.
