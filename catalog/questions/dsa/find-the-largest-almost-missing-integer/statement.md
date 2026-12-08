A window is a run of `k` numbers that sit next to each other in `nums`. Sliding a window one step at a time over `nums` gives `nums.length - k + 1` windows in all.

A number is almost missing when it shows up in exactly one of those windows. A number that appears twice inside the same window still counts for only that one window.

Return the largest almost missing number, or -1 when no number is almost missing.

## Constraints

- `1 <= nums.length <= 50`
- `0 <= nums[i] <= 50`
- `1 <= k <= nums.length`
