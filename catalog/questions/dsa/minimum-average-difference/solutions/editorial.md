## Repeated summation by slicing

For each index `i` from 0 to `n - 1`, we can sum the first `i + 1` elements to find the prefix sum, and sum the remaining `n - i - 1` elements to find the suffix sum. Dividing each by its element count gives the floor averages, whose absolute difference can be tracked.

Because slicing and summing an array takes `O(n)` time, doing this for all `n` indices requires `O(n^2)` time. With `n <= 10^5`, `10^10` operations will exceed time limits. Auxiliary space is `O(n)` due to slices.

## Running prefix sum

Repeated summation does duplicate work: moving from index `i - 1` to `i` simply adds `nums[i]` to the prefix and removes it from the suffix.

We can compute the total sum of the entire array in a single initial pass. Then, iterate through the array while maintaining a running `left_sum`. At index `i`:
- Add `nums[i]` to `left_sum`.
- Compute `right_sum = total_sum - left_sum`.
- The prefix average is `left_sum // (i + 1)`.
- If `i = n - 1`, the suffix is empty, so its average is defined as 0. Otherwise, it is `right_sum // (n - i - 1)`.
- The average difference is `abs(left_avg - right_avg)`.

If this difference is strictly less than the smallest difference observed so far, update the best difference and record `i`. Using strict `<` ensures ties automatically keep the smallest index.

Walkthrough on `nums = [4, 2, 0]`:
- `total_sum = 6`.
- Index 0: `left_sum = 4`, `right_sum = 2`. `left_avg = 4 // 1 = 4`, `right_avg = 2 // 2 = 1`. Difference: `|4 - 1| = 3`. Best index is 0.
- Index 1: `left_sum = 6`, `right_sum = 0`. `left_avg = 6 // 2 = 3`, `right_avg = 0 // 1 = 0`. Difference: `|3 - 0| = 3`. Ties index 0; index 0 stays.
- Index 2: `left_sum = 6`, `right_sum = 0`. `left_avg = 6 // 3 = 2`, `right_avg = 0`. Difference: `|2 - 0| = 2`. New minimum: best index is 2.

This linear scan runs in `O(n)` time and uses `O(1)` auxiliary space.
