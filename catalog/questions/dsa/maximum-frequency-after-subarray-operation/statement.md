The input is an array `nums` with `n` entries, plus a target integer `k`.

You must perform this operation exactly once:

- Pick a block of consecutive positions, from index `i` to index `j`, so that `0 <= i <= j <= n - 1`.
- Choose any integer `x`, negative or zero allowed, and add it to every value in the block.

Return the largest number of positions that hold the value `k` after the operation.

## Constraints

- `1 <= n == nums.length <= 10^5`
- `1 <= nums[i] <= 50`
- `1 <= k <= 50`
