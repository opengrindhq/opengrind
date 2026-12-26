You are given `nums`, a list of distinct whole numbers sorted from smallest to largest, and a whole number `k`.

Start at the first value of `nums` and count upward. A number above the first value is missing if it is not in `nums`. Return the `k`th missing number.

Numbers below the first value never count. The answer can be larger than the last value.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 5 * 10^4`
- `1 <= nums[i] <= 10^7`
- `nums` is sorted in increasing order and has no repeated values.
- `1 <= k <= 10^8`
