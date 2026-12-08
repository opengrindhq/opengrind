You are given an array of integers `nums` and a window size `k`. A window covers `k` consecutive numbers. It starts over the left end of the array and slides one place to the right at a time, until its right end reaches the last number.

Return the largest number inside the window at each position, from the leftmost window to the rightmost. The answer has `nums.length - k + 1` numbers.

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^4 <= nums[i] <= 10^4`
- `1 <= k <= nums.length`
