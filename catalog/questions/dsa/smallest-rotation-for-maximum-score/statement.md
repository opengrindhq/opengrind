An array `nums` has `n` entries. Every entry is a whole number from 0 up to `n - 1`.

Rotating the array by `k` places gives a new array. It starts with the entry `nums[k]`, runs on to the end, then wraps around to the start and finishes with the entries before index `k`. Positions in the new array start at 0.

After a rotation, an entry scores one point when its value is at most its position in the new array.

Return the rotation `k`, from 0 to `n - 1`, that gives the highest total score. If several rotations tie for the highest score, return the smallest of them.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] < nums.length`
