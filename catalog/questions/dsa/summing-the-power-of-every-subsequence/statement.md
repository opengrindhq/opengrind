You get a list `nums` of positive integers and a positive integer `k`.

A subsequence is a choice of some positions in `nums`, kept in their original order. Positions are what count, so two equal numbers at different positions give two different subsequences.

The power of a subsequence is how many of its own subsequences have values that add up to exactly `k`. These are told apart by position too.

<figure data-figure="question"></figure>

Return the sum of the powers of every subsequence of `nums`, modulo `10^9 + 7`.

## Constraints

- `1 <= nums.length <= 100`
- `1 <= nums[i] <= 10^4`
- `1 <= k <= 100`
