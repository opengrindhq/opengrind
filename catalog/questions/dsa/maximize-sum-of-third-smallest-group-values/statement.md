You get a list of integers, `nums`. Split the list into contiguous pieces so that every value belongs to exactly one piece. Each piece must hold at least 3 values.

A piece scores its third-smallest value: sort the piece from smallest to largest and take the third number. Equal values count separately.

Return the largest total score that a valid split can reach. If `nums` has fewer than 3 values, no valid split exists, so return -1.

## Constraints

- `1 <= nums.length <= 1000`
- `0 <= nums[i] <= 10^9`
