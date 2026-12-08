You are provided with a list of integers `nums` and a count `k`.

In each modification step, pick any index `i` and flip the sign of `nums[i]` from positive to negative or vice versa (`nums[i] = -nums[i]`). Perform this sign flip exactly `k` times in total. You are allowed to select the same index repeatedly.

Calculate the maximum possible sum of all elements in the list after applying all `k` operations.

## Constraints

- `1 <= nums.length <= 10^4`
- `-100 <= nums[i] <= 100`
- `1 <= k <= 10^4`
