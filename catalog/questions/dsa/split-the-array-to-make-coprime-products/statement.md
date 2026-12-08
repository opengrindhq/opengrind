You are given an array `nums` of `n` integers, indexed from `0`.

A cut after index `i`, for `0 <= i <= n - 2`, splits the array into a left part (indices `0` to `i`) and a right part (indices `i + 1` to `n - 1`). The cut is good when the product of the left part and the product of the right part are coprime, meaning their greatest common divisor is `1`.

Return the smallest index `i` after which a good cut exists. Return `-1` if no cut is good.

## Constraints

- `1 <= n == nums.length <= 10^4`
- `1 <= nums[i] <= 10^6`
