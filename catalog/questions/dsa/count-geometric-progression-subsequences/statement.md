Given an array `nums` of `N` integers and a ratio `ratio`, count the subsequences of length 3 that form a geometric progression with common ratio `ratio`.

A subsequence is a choice of positions `i < j < k`. It counts when `nums[j]` equals `nums[i]` times `ratio`, and `nums[k]` equals `nums[j]` times `ratio`. Two subsequences differ when their positions differ, so equal values at different positions count separately.

Return the count modulo `10^9 + 7`.

## Constraints

- `3 <= N <= 10^4`, where `N` is the length of `nums`
- `1 <= ratio <= 10^4`
- `1 <= nums[i] <= 10^9`
