A list of `n` distinct integers was built by taking an ascending run of values and moving some of its last values to the front. The last `m` values were moved to the front, for some `m` from 1 to `n`. Moving all `n` values gives back the original order. For example, `[0, 1, 2, 4, 5, 6, 7]` moved four places becomes `[4, 5, 6, 7, 0, 1, 2]`.

Return the smallest value in the list. Your method must run in O(log n) time.

## Constraints

- `1 <= nums.length <= 5 * 10^3`
- `-5 * 10^3 <= nums[i] <= 5 * 10^3`
- All the integers in `nums` are distinct.
