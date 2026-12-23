You are given a list of integers `nums`. Half of its values are positive and half are negative. There are no zeros, and values can repeat.

Rearrange the values so that:

- The first value is positive, and from there the signs take turns: positive, negative, positive, negative.
- The positive values keep the order they had in `nums`, and so do the negative values.

<figure data-figure="question"></figure>

Return the rearranged list. You may build a new list instead of changing `nums`.

## Constraints

- `2 <= nums.length <= 2 * 10^5`
- `nums.length` is even
- `1 <= |nums[i]| <= 10^5`
- `nums` has equal numbers of positive and negative values
