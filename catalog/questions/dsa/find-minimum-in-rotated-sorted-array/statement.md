A list of `n` distinct integers was sorted in ascending order. Then its last `m` values were moved, in order, to the front, for some `m` from 1 to `n`. Moving all `n` values gives back the sorted list. For example, `[0, 1, 2, 4, 5, 6, 7]` with its last four values moved becomes `[4, 5, 6, 7, 0, 1, 2]`.

<figure data-figure="question"></figure>

Given the list `nums`, return its smallest value. Your method must run in O(log n) time.

## Constraints

- `1 <= nums.length <= 5 * 10^3`
- `-5 * 10^3 <= nums[i] <= 5 * 10^3`
- All the integers in `nums` are distinct.
