You are given an array `nums` that is a permutation of the integers from `0` to `n - 1`.

A global inversion is a pair of positions `i < j` where `nums[i] > nums[j]`. A local inversion is a position `i` where `nums[i] > nums[i + 1]`, so the two values sit side by side.

Return `true` if the number of global inversions equals the number of local inversions, and `false` otherwise.

## Constraints

- `1 <= n <= 10^5`
- `0 <= nums[i] < n`
- All the integers of `nums` are unique.
- `nums` is a permutation of the integers from `0` to `n - 1`.
