You get an array `nums` of `n` integers and a budget `k`.

Take any contiguous subarray. In one operation you may add 1 to a single element of that subarray. A subarray counts when it can be turned into a non-decreasing sequence with at most `k` operations. Each subarray is judged on its own, so changes made for one never carry over to another.

Return how many subarrays count.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
- `1 <= k <= 10^9`
