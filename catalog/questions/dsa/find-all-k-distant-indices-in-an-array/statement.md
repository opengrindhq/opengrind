You are given a list `nums` of integers, a value `key` that appears in `nums`, and a distance `k`. An index `i` counts when some index `j` holds the key, so `nums[j]` equals `key`, and `|i - j| <= k`. The two may be the same index, so a position that holds the key always counts.

Return every index that counts, once each, in increasing order.

The picture shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 1000`
- `1 <= nums[i] <= 1000`
- `key` is a value that appears in `nums`.
- `1 <= k <= nums.length`
