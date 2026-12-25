You are given a list `nums` of positive whole numbers and a positive whole number `p`. Remove one run of neighbouring values so that the values left add up to a multiple of `p`.

The run may be empty: if the whole list already adds up to a multiple of `p`, nothing has to go. You may not remove the whole list.

Return the length of the shortest run that works, or `-1` if no run works.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
- `1 <= p <= 10^9`
