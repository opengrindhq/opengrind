You are given an array `nums` of length `n`.

Each rotation takes the last element and places it at the front. After `k` rotations the array is `a_k`. Let `F(k)` be the weighted total where every index `i`, counted from 0, contributes `i` times `a_k[i]`.

Find the largest total among `F(0)`, `F(1)`, and so on up to `F(n - 1)`. That value can be too big for a 32-bit integer.

## Constraints

- `n == nums.length`
- `1 <= n <= 10^5`
- `-100 <= nums[i] <= 100`
