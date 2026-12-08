You are given a list of integers, `nums`, sorted from smallest to largest. Values can repeat. You are also given a number, `target`.

Find the first and the last position where `target` appears in the list. Positions start at 0. Return them as `[first, last]`. If `target` does not appear at all, return `[-1, -1]`.

The algorithm must run in O(log n) time, where n is the length of the list.

## Constraints

- `0 <= nums.length <= 10^5`
- `-10^9 <= nums[i] <= 10^9`
- `nums` is sorted in non-decreasing order.
- `-10^9 <= target <= 10^9`
