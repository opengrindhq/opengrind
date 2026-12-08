Given a list of integers `nums` and an integer `k`, consider every non-empty subsequence of `nums` that has at most `k` elements. A subsequence keeps the original order of the elements it takes. Two subsequences are different when they use different positions, even if their values match.

For each such subsequence, add its smallest element to its largest element. Return the sum of these values over all the subsequences, modulo `10^9 + 7`.

A subsequence with one element counts as its own smallest and largest element.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^9`
- `1 <= k <= min(70, nums.length)`
