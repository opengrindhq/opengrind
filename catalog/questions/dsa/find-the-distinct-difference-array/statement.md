You are given a list `nums` of length `n`, indexed from `0`.

Build a list `diff` of the same length. The value `diff[i]` is the number of distinct values in the part from `nums[0]` up to and including `nums[i]`, minus the number of distinct values in the part from `nums[i + 1]` to the last element. The part after the last index is empty and has no distinct values.

Return `diff`.

## Constraints

- `1 <= n <= 50`
- `1 <= nums[i] <= 50`
