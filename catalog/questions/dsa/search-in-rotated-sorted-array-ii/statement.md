An array of integers was sorted in non-decreasing order, then rotated at some position. A rotation moves a block from the front to the back, so the array can start in the middle of the sorted order and wrap around. Values may repeat.

Given the rotated array `nums` and a number `target`, answer whether `target` appears in `nums`: `true` for yes, `false` for no. Aim to use as few comparisons as you can: do better than looking at every value whenever the order allows it.

## Constraints

- `1 <= nums.length <= 5000`
- `-10^4 <= nums[i] <= 10^4`
- `nums` was rotated at some position (possibly not at all, so it may be simply sorted).
- `-10^4 <= target <= 10^4`
