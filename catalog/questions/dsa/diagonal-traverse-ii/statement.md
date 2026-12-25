You are given a list of rows, `nums`. Row `i` holds `nums[i].length` numbers, and rows can have different lengths. Values can repeat.

A **diagonal** is all the cells with the same row number + column number. Diagonal 0 is the top-left cell alone.

Return every value as one list, reading the diagonals in order from diagonal 0. Read each diagonal from its lowest cell up: the cell with the largest row number first, and the one with the smallest last.

A row that is too short to reach a diagonal has no cell on it, and is skipped there.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i].length <= 10^5`
- The total number of cells, the sum of all `nums[i].length`, is at most `10^5`
- `1 <= nums[i][j] <= 10^5`
