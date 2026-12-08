You are given an array of positive whole numbers `nums` and a number `x`. In one operation you take either the first value or the last value of the array. Subtract the value you took from `x`, and remove it from the array. The array gets shorter after each operation, so the next operation sees what is left.

Return the fewest operations that bring `x` to exactly zero. If no sequence of operations does this, return -1.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^4`
- `1 <= x <= 10^9`
