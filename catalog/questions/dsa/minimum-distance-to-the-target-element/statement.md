You are given a list `nums`, indexed from 0, and two integers `target` and `start`. The value `target` appears at least once in `nums`.

Find a position `i` where `nums[i]` equals `target` and where the distance between `i` and `start` is as small as possible. The distance between two positions is the absolute difference of their indexes.

Return that smallest distance.

## Constraints

- `1 <= nums.length <= 1000`
- `1 <= nums[i] <= 10^4`
- `0 <= start < nums.length`
- `target` appears in `nums`.
