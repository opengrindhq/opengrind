You get an array of positive integers `nums` and an integer `key`.

A value **follows** the key each time it sits directly after `key` in the array: `nums[i]` equals `key` and `nums[i + 1]` is that value. The key can follow itself.

<figure data-figure="question"></figure>

Return the value that follows the key the most times.

## Constraints

- `2 <= nums.length <= 1000`
- `1 <= nums[i] <= 1000`
- `key` appears in `nums` at least once before the last position, so at least one value follows it.
- Exactly one value has the highest count.
