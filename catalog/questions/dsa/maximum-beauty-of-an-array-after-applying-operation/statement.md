An integer array `nums` and a non-negative integer `k` are given.

In a single step on index `i`, you may replace `nums[i]` with any integer lying in the closed interval `[nums[i] - k, nums[i] + k]`. This operation may be performed on each index at most once.

The beauty of the array represents the maximum number of elements in a subsequence that all share the exact same value.

Return the maximum possible beauty attainable after modifying the elements.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i], k <= 10^5`
