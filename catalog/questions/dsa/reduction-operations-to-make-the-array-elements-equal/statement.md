You are given an integer array `nums`. Repeat the following move until every value in the array is the same.

Each move works like this. Find the largest value in the array. If that value appears in several places, pick the leftmost place. Then find the next value below the largest one, meaning the biggest value that is still smaller than it. Lower the chosen place to that next value.

Return the number of moves needed to make every value in `nums` equal.

## Constraints

- `1 <= nums.length <= 5 * 10^4`
- `1 <= nums[i] <= 5 * 10^4`
