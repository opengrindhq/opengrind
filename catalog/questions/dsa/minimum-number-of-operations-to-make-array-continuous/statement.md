You are given a list of integers `nums`. In one operation, you replace any one element with any integer.

The list is *continuous* when both of these hold:

- All its elements are different.
- The largest element minus the smallest equals `nums.length - 1`.

So the elements are consecutive integers with no gaps, in any order.

<figure data-figure="question"></figure>

Return the fewest operations that make `nums` continuous. Return `0` if it already is.

Values in `nums` may repeat.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
