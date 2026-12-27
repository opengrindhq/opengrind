You are given an array `nums` of `n` whole numbers, each from 0 to `n - 1`. Values can repeat.

Rotating the array by `k` moves its first `k` entries, in order, to the end. So the rotated array starts with `nums[k]`. Positions in it are counted from 0.

After a rotation, an entry scores one point when its value is at most its position in the rotated array.

Return the rotation `k`, from 0 to `n - 1`, with the highest total score. If several rotations tie, return the smallest of them.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] < nums.length`
