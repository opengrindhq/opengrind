You are given an array `nums` and a number `k`. Count the subarrays whose bitwise AND is equal to `k`.

A subarray is one or more values next to each other in `nums`. The bitwise AND of its values has a 1 in a binary place only when every one of them has a 1 there. The AND of a single value is the value itself.

<figure data-figure="question"></figure>

Two subarrays at different positions count separately, even when they hold the same values. Return 0 when no subarray matches. The count can be larger than a 32-bit integer can hold.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^9`
- `0 <= k <= 10^9`
