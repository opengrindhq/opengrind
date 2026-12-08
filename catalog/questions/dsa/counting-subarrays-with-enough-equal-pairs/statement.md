You are given an array `nums` of positive integers and an integer `k`.

Two positions `i < j` form an equal pair when `nums[i] == nums[j]`. A subarray is good when it contains at least `k` equal pairs, counting only pairs whose two positions both lie inside the subarray. A subarray is a contiguous, non-empty part of the array.

Return the number of good subarrays. The answer can be larger than a 32-bit integer.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i], k <= 10^9`
