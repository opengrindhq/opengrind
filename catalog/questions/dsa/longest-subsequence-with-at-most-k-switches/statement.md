You are given `nums`, a list of integers, and `k`, a number of switches.

Keep some elements of `nums` in their original order and drop the rest. Each place where two neighbouring kept elements hold different values is one **switch**.

Return the length of the longest subsequence you can keep with at most `k` switches.

<figure data-figure="question"></figure>

Values can repeat. You may use fewer than `k` switches, or none.

## Constraints

- `1 <= nums.length <= 5 * 10^3`
- `1 <= nums[i] <= 10^9`
- `0 <= k <= min(50, nums.length)`
