You get an array of integers `nums` and an integer `key`.

For each value `target` in `nums`, count the positions `i` where `nums[i]` equals `key` and `nums[i + 1]` equals `target`. Put simply, count how many times `target` sits directly after a `key`.

Return the value with the highest count.

## Constraints

- `2 <= nums.length <= 1000`
- `1 <= nums[i] <= 1000`
- `key` appears in `nums` at least once before the last position, so at least one value follows it
- The highest count belongs to exactly one value.
