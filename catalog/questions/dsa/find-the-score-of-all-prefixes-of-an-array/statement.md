The conversion array of an array `arr` has one value for each position. At position `i` it holds `arr[i]` plus the largest value among `arr[0]` through `arr[i]`.

The score of an array is the sum of its conversion array.

You are given a list of integers `nums`. Return a list `ans` of the same length, where `ans[i]` is the score of the first `i + 1` values of `nums`.

<figure data-figure="question"></figure>

Values can repeat. A score can be too large for a 32-bit integer.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
