You are given a list `nums` of positive integers and an integer `p`. Count the subsequences of `nums` whose product is at most `p`.

<figure data-figure="question"></figure>

A subsequence keeps at least one element of `nums`, in the original order. Its product is all its values multiplied together, or the value itself when there is only one.

Values can repeat. Equal values at different positions give different subsequences.

If no subsequence fits, return `0`. The count can be huge, so return it modulo `10^9 + 7`.

## Constraints

- `1 <= nums.length <= 1000`
- `1 <= nums[i] <= 1000`
- `1 <= p <= 1000`
