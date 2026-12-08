You are given an integer array `nums` that is sorted in non-decreasing order.

For each position `i`, add up the absolute difference between `nums[i]` and every other value in the array, leaving out the value at position `i` itself. Build a new array `result` where `result[i]` is that total.

Return `result`.

## Constraints

- `2 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^4`
- `nums[i] <= nums[i + 1]` for every valid `i`
