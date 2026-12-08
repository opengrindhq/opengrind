You get a list `nums` (0-indexed) and a number `k`. An index `i` is good when all of these hold:

- `k <= i` and `i < nums.length - k`, so there are `k` values on each side of it;
- the `k` values just before index `i` never rise from one value to the next, so each value is at least the one after it;
- the `k` values just after index `i` never fall from one value to the next, so each value is at most the one after it.

Return every good index in increasing order. If there are none, return an empty list.

## Constraints

- `3 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^6`
- `1 <= k <= nums.length / 2`
