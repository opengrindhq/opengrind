A list of integers is given. Find a position where the numbers before it add up to the same total as the numbers after it. The number at the position itself belongs to neither side.

An empty side has a total of 0. So the first position has nothing on its left, and the last position has nothing on its right.

Positions count from 0. Return the leftmost position that works, or -1 if no position works.

## Constraints

- `1 <= nums.length <= 10^4`
- `-1000 <= nums[i] <= 1000`
