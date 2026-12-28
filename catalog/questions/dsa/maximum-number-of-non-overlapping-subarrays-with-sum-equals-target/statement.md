You have a list of integers `nums` and an integer `target`. A subarray is one or more elements next to each other in `nums`.

Pick as many subarrays as you can. Each one must sum to exactly `target`, and no two may share a position. Two picked subarrays may sit right next to each other.

<figure data-figure="question"></figure>

Return how many subarrays you can pick at most. If none sums to `target`, return `0`.

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^4 <= nums[i] <= 10^4`
- `0 <= target <= 10^6`
