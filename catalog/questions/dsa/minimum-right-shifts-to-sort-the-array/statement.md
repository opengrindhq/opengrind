You have a row of distinct positive integers, `nums`. One right shift moves every value one place to the right, and the value in the last place wraps around to the first place.

<figure data-figure="question"></figure>

Return the fewest right shifts that leave the row in ascending order. If no number of shifts can do it, return `-1`. A row that is already in order needs 0 shifts.

## Constraints

- `1 <= nums.length <= 100`
- `1 <= nums[i] <= 100`
- Every value in `nums` is different
