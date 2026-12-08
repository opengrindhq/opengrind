You are given a list of integers `nums` sorted in non-decreasing order, and an integer `target`.

Find every pair of positions `i < j` where `nums[i] + nums[j]` equals `target`. Each pair of positions counts once, so repeated values can give repeated pairs.

Return a list with one entry `[nums[i], nums[j]]` for each such pair. Return an empty list if there is no such pair. The order of the entries does not matter.

## Constraints

- `2 <= nums.length <= 10^5`
- `-10^4 <= nums[i] <= 10^4`
- `nums` is sorted in non-decreasing order
- The number of matching pairs is at most `10^5`
- `-2 * 10^4 <= target <= 2 * 10^4`
