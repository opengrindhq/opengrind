Consider an array of integers `nums` and a positive integer `k`.

A sequence of size `2 * x` has a value. Take its first `x` elements and find their OR. Take its last `x` elements and find their OR. The value is the first OR XOR the second OR.

Return the largest value of any subsequence of `nums` with exactly `2 * k` elements. A subsequence keeps the order of `nums` and may skip any elements.

## Constraints

- `2 <= nums.length <= 400`
- `1 <= nums[i] < 128`
- `1 <= k`
- `2 * k <= nums.length`
