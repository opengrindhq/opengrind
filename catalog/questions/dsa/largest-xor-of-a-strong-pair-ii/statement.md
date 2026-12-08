You are given a 0-indexed array of integers `nums`. Two values `x` and `y` form a strong pair when the gap between them is at most the smaller of the two: `|x - y| <= min(x, y)`.

Choose two values from `nums` that form a strong pair and have the largest bitwise XOR among all such pairs. The two values may be the same value, so every value pairs with itself.

Return that largest XOR. Doing this quickly matters: the array can be long, so checking every pair one by one is too slow for the largest inputs.

## Constraints

- `1 <= nums.length <= 5 * 10^4`
- `1 <= nums[i] <= 2^20 - 1`
