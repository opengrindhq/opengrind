Given an array of integers `nums`, return an array `flags` of the same length.

`flags[0]` is 1.

For every other index `i`, `flags[i]` is 1 if `nums[i]` is larger than `nums[i - 1]`, and 0 otherwise. Two equal neighbours give 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^9 <= nums[i] <= 10^9`
