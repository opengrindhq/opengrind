You are given a list of whole numbers `nums`, and two whole numbers `modulo` and `k`. A position is marked when `nums[i] % modulo` equals `k`.

A contiguous, non-empty part of the list is interesting when the number of marked positions inside it, call that `cnt`, satisfies `cnt % modulo == k`.

Return how many contiguous parts of the list are interesting.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
- `1 <= modulo <= 10^9`
- `0 <= k < modulo`
