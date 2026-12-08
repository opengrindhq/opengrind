## Check every index triplet

A direct approach checks all index triplets `i < j < k` using three nested loops. For each combination, verify whether `nums[j] - nums[i] == diff` and `nums[k] - nums[j] == diff`. If both conditions are satisfied, increment the triplet count.

With `n <= 200`, there are `C(200, 3) ~ 1.3 * 10^6` combinations to check. With limits this small, the O(n³) brute force is acceptable, and it uses O(1) auxiliary space.

## Hash set lookup for target values

We can optimize to linear time by recognizing that for any first element `x`, the other two elements of an arithmetic triplet must be `x + diff` and `x + 2 · diff`.

Because `nums` is strictly increasing, all elements are unique. Any valid triplet `(i, j, k)` maps uniquely to its starting value `x = nums[i]`. We can insert all elements of `nums` into a hash set, then iterate through each number `x` and check whether both `x + diff` and `x + 2 · diff` exist in the set.

Walkthrough on `nums = [1, 3, 5, 8, 10]` with `diff = 2`:

- Set of values: `{1, 3, 5, 8, 10}`.
- `x = 1`: `1 + 2 = 3` (in set) and `1 + 4 = 5` (in set). Both exist: found triplet `(1, 3, 5)`. Count = 1.
- `x = 3`: `3 + 2 = 5` (in set), but `3 + 4 = 7` (not in set).
- `x = 5`: `5 + 2 = 7` (not in set).
- `x = 8`: `8 + 2 = 10` (in set), but `8 + 4 = 12` (not in set).
- `x = 10`: `10 + 2 = 12` (not in set).

Result: `1`.

Inserting into and querying the hash set takes O(1) on average per element. This requires O(n) time and O(n) auxiliary space.
