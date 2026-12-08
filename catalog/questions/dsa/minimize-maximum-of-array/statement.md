You have an array `nums` of whole numbers, none of them negative. In one move, choose a position `i` that comes after the first one and whose value is above zero. Take one unit away from `nums[i]` and add it to `nums[i - 1]`.

Make any number of moves. Return the smallest value that the largest number in the array can be made to reach.

## Constraints

- `2 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^9`
