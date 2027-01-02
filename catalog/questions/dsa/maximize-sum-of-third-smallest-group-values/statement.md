You get a list of integers, `nums`. Cut it into contiguous pieces, so that every value is in exactly one piece. Each piece must hold at least 3 values. Keeping the whole list as one piece is allowed.

A piece scores its third-smallest value: sort the piece from smallest to largest and take the third number. Equal values count separately, so `[2, 2, 5]` scores 5.

<figure data-figure="question"></figure>

Return the largest total score any valid split can reach. If `nums` has fewer than 3 values, no valid split exists, so return -1.

## Constraints

- `1 <= nums.length <= 1000`
- `0 <= nums[i] <= 10^9`
