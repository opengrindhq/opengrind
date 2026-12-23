A list of `n` integers was sorted in ascending order. Values may repeat. Then the first `k` values were moved, in order, to the back, for some `k` from 1 to `n`. Moving all `n` values gives back the sorted list.

For example, `[1, 2, 3, 3, 3, 3, 3]` with its first three values moved becomes `[3, 3, 3, 3, 1, 2, 3]`.

<figure data-figure="question"></figure>

Given the list `nums` as it is now, return its smallest value. Use as few comparisons as you can.

## Constraints

- `1 <= nums.length <= 5000`
- `-5000 <= nums[i] <= 5000`
- `nums` was sorted in ascending order, then rotated as above.
