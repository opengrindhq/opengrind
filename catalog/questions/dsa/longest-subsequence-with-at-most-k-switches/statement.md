Pick a subsequence from `nums`, a list of integers: keep some of its elements in their original order and drop the rest. Here `k` is a non-negative integer, and `nums` has at least one element.

Count the places where two neighbouring kept elements hold different values. A subsequence is acceptable when that count is at most `k`.

Report the length of the longest acceptable subsequence.

## Constraints

- `1 <= nums.length <= 5 * 10^3`
- `1 <= nums[i] <= 10^9`
- `0 <= k <= min(50, nums.length)`
