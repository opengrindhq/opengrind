You are given an array `nums` of `3 * n` integers. Remove exactly `n` of them, from any positions. The `2 * n` that stay keep their order.

The first `n` that stay are the left half, and the last `n` are the right half. The difference is the sum of the left half minus the sum of the right half. It can be negative.

Return the smallest difference you can get.

In the picture `n` is 3, so three values go and six stay.

<figure data-figure="question"></figure>

## Constraints

- `nums.length == 3 * n`
- `1 <= n <= 10^5`
- `1 <= nums[i] <= 10^5`
- Values may repeat.
