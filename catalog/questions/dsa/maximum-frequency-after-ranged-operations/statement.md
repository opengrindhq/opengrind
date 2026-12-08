You have a list of whole numbers, `nums`, and a fixed number of operations, `num_operations`. Each operation picks an index that no earlier operation picked, and adds a whole number from `-k` to `k` (both included) to the element at that index. Carry out exactly `num_operations` operations, choosing the indices and the amounts as you like. An amount of 0 is allowed.

Return the highest frequency you can reach: the largest number of elements that share one value after the operations.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
- `0 <= k <= 10^9`
- `0 <= num_operations <= nums.length`
