You have a list of positive integers, `nums`. One move does this:

1. Pick two different positions `i` and `j` whose values are both above zero. The two values may be equal.
2. Add the remainder `nums[i] % nums[j]` to the end of the list.
3. Delete the values at positions `i` and `j`.

The new value can be zero. A zero stays in the list, but it can't be picked for a move.

<figure data-figure="question"></figure>

Make any number of moves, including none. Return the fewest values the list can end up with.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
