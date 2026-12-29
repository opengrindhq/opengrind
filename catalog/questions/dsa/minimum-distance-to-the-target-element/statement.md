You are given a list of integers `nums`, indexed from 0, and two integers `target` and `start`.

Find a position `i` where `nums[i]` equals `target` and the distance between `i` and `start` is as small as possible. The distance between two positions is the absolute difference of their indexes.

<figure data-figure="question"></figure>

Return that smallest distance. If position `start` itself holds `target`, the distance is 0.

## Constraints

- `1 <= nums.length <= 1000`
- `1 <= nums[i] <= 10^4`
- `0 <= start < nums.length`
- `target` appears in `nums` at least once.
