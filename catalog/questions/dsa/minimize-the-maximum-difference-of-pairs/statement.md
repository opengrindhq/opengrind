You are given a list of integers `nums` and an integer `p`. Choose `p` pairs of positions in the list. No position may be in more than one pair, but equal values at different positions can be paired.

The gap of a pair is the absolute difference between its two values.

<figure data-figure="question"></figure>

Choose the pairs so that the widest gap among them is as small as possible. Return that widest gap. When `p` is 0 there are no pairs, so return 0.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^9`
- `0 <= p <= nums.length / 2`
