You have a row of distinct positive whole numbers. One right shift moves every value one place to the right, and the value in the last place wraps around to the first place.

Return the fewest right shifts that leave the row in ascending order. If no number of shifts can sort it, return `-1`. A row that is already in order needs zero shifts.

## Constraints

- `1 <= nums.length <= 100`
- `1 <= nums[i] <= 100`
- Every value in `nums` is different
