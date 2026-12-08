You have a list of positive whole numbers. One move does this: pick two different positions `i` and `j` whose values are both above zero. Add the remainder of `nums[i] % nums[j]` to the end of the list, then delete the values at positions `i` and `j`. The new value can be zero. A zero stays in the list, but it cannot be picked for a move.

Make any number of moves, including none. Return the fewest values the list can end up with.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
