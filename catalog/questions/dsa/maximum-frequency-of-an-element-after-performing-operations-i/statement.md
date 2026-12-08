You have an array `nums` and two whole numbers, `k` and `num_operations`. You will perform `num_operations` operations. In each operation, pick an index that no earlier operation picked, and add to that element any whole number from `-k` to `k`, both included.

Return the largest number of elements that can end up equal to one shared value.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^5`
- `0 <= k <= 10^5`
- `0 <= num_operations <= nums.length`
