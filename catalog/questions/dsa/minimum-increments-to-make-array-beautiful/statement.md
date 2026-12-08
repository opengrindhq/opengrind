You are given a list `nums` with `n` numbers and a whole number `k`. One operation adds 1 to a single entry of `nums`. You may apply as many operations as you like, to any entries.

A list is good when every run of at least three neighboring entries contains an entry whose value is `k` or more. Put another way, the largest value in every such run is at least `k`.

Return the fewest operations needed to make `nums` good.

## Constraints

- `3 <= n == nums.length <= 10^5`
- `0 <= nums[i] <= 10^9`
- `0 <= k <= 10^9`
