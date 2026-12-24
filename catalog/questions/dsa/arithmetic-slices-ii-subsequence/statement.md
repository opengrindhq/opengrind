You are given a list `nums` of integers. Return how many of its subsequences are arithmetic.

A subsequence keeps some of the values in their original order and may drop the rest. It is arithmetic when it has at least three values and the step from each value to the next is always the same. The step can be positive, negative or zero.

Two subsequences are different when they use different positions in `nums`, even if their values match.

If there are no arithmetic subsequences, return 0. The answer always fits in a 32-bit signed integer.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 1000`
- `-2^31 <= nums[i] <= 2^31 - 1`
