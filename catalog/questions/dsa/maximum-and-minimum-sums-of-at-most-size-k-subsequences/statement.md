You are given a list of integers `nums` and an integer `k`. Look at every non-empty subsequence of `nums` with at most `k` elements. A subsequence takes any of the elements and keeps them in their original order. Two subsequences are different when they use different positions, even if their values match.

For each of these subsequences, add its smallest element to its largest element. A subsequence with one element adds that element twice, because it is both.

<figure data-figure="question"></figure>

Return the sum of all these values, modulo `10^9 + 7`.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^9`
- `1 <= k <= min(70, nums.length)`
