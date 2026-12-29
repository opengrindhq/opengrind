You are given a list of integers `nums` and a number `k`. Pick `k` of the integers by position, and take the bitwise AND of the values you picked. Two picks are different when they use different positions, even if the values are the same.

Find the largest AND that any pick can give, and how many picks give it. Return a list of two integers: the largest AND, then the number of picks modulo `1000000007`.

<figure data-figure="question"></figure>

When `k` is 1, the AND of a pick is the one value in it.

## Constraints

- `1 <= k <= nums.length <= 100000`
- `0 <= nums[i] <= 10^9`
