You are given an array of positive integers, `nums`. Cut it into one or more contiguous pieces so that every element belongs to exactly one piece.

A piece is good when it is one of these:

- two equal values in a row, such as `[4, 4]`;
- three equal values in a row, such as `[9, 9, 9]`;
- three values in a row that rise by exactly one each step, such as `[3, 4, 5]`. A rise of two, as in `[1, 3, 5]`, does not count.

Return `true` if some way of cutting the array uses only good pieces. Otherwise return `false`.

## Constraints

- `2 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^6`
