You get `nums`, a list of positive integers.

Pick two subsequences of `nums`, called `first` and `second`. Both must be non-empty, and they must not share a position: each index of `nums` can go into at most one of them. Two picks count as different when they use different positions, so equal values at different positions give different picks.

Count the ordered pairs (`first`, `second`) where the GCD of the values in `first` equals the GCD of the values in `second`. Swapping the two sides gives another pair, and both count.

Return the count modulo 1000000007.

## Constraints

- `1 <= nums.length <= 200`
- `1 <= nums[i] <= 200`
