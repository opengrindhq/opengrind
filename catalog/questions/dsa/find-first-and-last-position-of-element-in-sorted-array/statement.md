You are given a list of integers, `nums`, sorted from smallest to largest. Values can repeat, and the list can be empty. You are also given an integer, `target`.

<figure data-figure="question"></figure>

Return the first and the last position where `target` appears, as `[first, last]`. Positions start at 0. If `target` appears once, both are the same. If it doesn't appear, return `[-1, -1]`.

Your algorithm must run in O(log n) time, where n is the length of the list.

## Constraints

- `0 <= nums.length <= 10^5`
- `-10^9 <= nums[i] <= 10^9`
- `nums` is sorted in non-decreasing order.
- `-10^9 <= target <= 10^9`
