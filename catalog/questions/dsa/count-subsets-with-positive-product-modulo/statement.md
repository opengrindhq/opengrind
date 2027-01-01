You are given a list of integers `nums` and an integer `k`. Count the ways to select exactly `k` of the integers so that their product is a positive number.

<figure data-figure="question"></figure>

Two selections are different when they use different positions. So equal values at different positions count as separate choices.

A product of zero is not positive. If `k` is 1, the product is the value itself. If no selection works, the answer is 0.

The count can be huge, so return it modulo 1000000007: the remainder after dividing by 1000000007.

## Constraints

- `1 <= nums.length <= 10^6`
- `1 <= k <= nums.length`
- `-10^9 <= nums[i] <= 10^9`
