## Count distinct positive values

To minimize the number of operations, we should always make the largest valid reduction at each step: choose `x` equal to the smallest positive element currently remaining in `nums`.

When we subtract `x` from all positive elements:
1. Every element equal to `x` becomes `0`.
2. Any two positive elements that were previously equal remain equal after the subtraction.
3. Elements that were already `0` are unaffected.

Therefore, each subtraction step completely eliminates the smallest distinct positive number from the array. No single operation can eliminate more than one distinct positive value because only elements equal to `x` reach `0`. Hence, the minimum number of operations is exactly the number of distinct positive values in `nums`.

### Walkthrough on `nums = [2, 7, 0, 4, 7]`

The positive values in `nums` are `2`, `7`, `4`, and `7`. The set of distinct positive numbers is `{2, 4, 7}`, which has size `3`.

| Step | Current `nums` | Smallest positive `x` | New `nums` after subtraction | Eliminated value |
|---|---|---|---|---|
| 1 | `[2, 7, 0, 4, 7]` | 2 | `[0, 5, 0, 2, 5]` | 2 |
| 2 | `[0, 5, 0, 2, 5]` | 2 | `[0, 3, 0, 0, 3]` | 4 (now 2) |
| 3 | `[0, 3, 0, 0, 3]` | 3 | `[0, 0, 0, 0, 0]` | 7 (now 3) |

All elements are now `0` after 3 operations.

### Complexity

- **Time:** `O(n)` where `n` is the length of `nums`, to insert each positive element into a hash set.
- **Space:** `O(n)` space for the hash set, which contains at most `n` distinct integers.
