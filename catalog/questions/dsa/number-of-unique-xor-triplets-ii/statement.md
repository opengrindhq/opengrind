Given an integer array `nums`, look at every triplet of indices `i <= j <= k`. Indices may repeat, so the three indices can be equal. For each triplet, compute `nums[i] ^ nums[j] ^ nums[k]`, where `^` is the bitwise XOR.

Return how many different values appear among those results.

## Constraints

- `1 <= nums.length <= 500`
- `0 <= nums[i] <= 1500`
