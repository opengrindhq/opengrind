You start on cell 0 of a row of cells numbered 0 to `n - 1`. Cell `i` holds a whole number `nums[i]`. From cell `i` you may jump forward to any cell from `i + 1` up to `i + nums[i]`, as long as that cell is in the row.

Return the fewest jumps that take you from cell 0 to the last cell. The last cell can always be reached.

## Constraints

- `1 <= nums.length <= 10^4`
- `0 <= nums[i] <= 1000`
- The last cell can always be reached from cell 0.
