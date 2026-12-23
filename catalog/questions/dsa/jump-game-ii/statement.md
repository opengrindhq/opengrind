You have a row of cells, `nums`, numbered from 0. You start on cell 0. The value at a cell is the longest jump you may make from it: from cell `i` you can jump forward to any cell from `i + 1` to `i + nums[i]`, as long as it is in the row. A value of 0 means you can't jump from there.

Return the fewest jumps that take you to the last cell. The last cell can always be reached. If there is only one cell, the answer is 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^4`
- `0 <= nums[i] <= 1000`
- The last cell can always be reached from cell 0.
