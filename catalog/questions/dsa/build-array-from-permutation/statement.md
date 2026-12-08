You are given an array `nums` of length `n`. It holds each whole number from `0` to `n - 1` exactly once, in some order.

Make a new array `ans` of the same length. The entry at position `i` is the value stored at the position that `nums[i]` names, so `ans[i] = nums[nums[i]]` for every index `i`.

Return `ans`.

## Constraints

- `1 <= nums.length <= 1000`
- `0 <= nums[i] < nums.length`
- Every value in `nums` is distinct.
