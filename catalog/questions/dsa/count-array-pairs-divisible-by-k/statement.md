You are given a list of positive integers `nums` and a positive integer `k`.

Count the pairs of positions `i < j` where the product `nums[i] * nums[j]` is divisible by `k`, and return the count. Equal numbers at different positions make different pairs. If no pair works, return `0`.

<figure data-figure="question"></figure>

The count can be larger than a 32-bit signed integer.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i], k <= 10^5`
