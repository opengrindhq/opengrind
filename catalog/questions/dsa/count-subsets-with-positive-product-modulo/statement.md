You are given a list of `N` integers and a number `K`. Count the ways to select exactly `K` of the integers so that their product is a positive number.

Two selections are different when they use different positions. So equal values at different positions count as separate choices.

A selection that contains a zero has product zero, which is not positive, so it is not counted.

Return the count modulo 1000000007.

## Constraints

- `1 <= nums.length <= 10^6`
- `1 <= k <= nums.length`
- `-10^9 <= nums[i] <= 10^9`
