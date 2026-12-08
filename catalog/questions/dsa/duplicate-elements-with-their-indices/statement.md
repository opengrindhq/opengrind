Given a list of integers `nums`, find every value that appears at least twice. Indices start at 0.

For each such value, make one row: the value first, then every index where it appears, in increasing order. Each row holds exactly one value, and every value that appears at least twice gets exactly one row.

Return the rows sorted by value, smallest first. Values that appear only once get no row. If no value repeats, return an empty list.

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^9 <= nums[i] <= 10^9`
