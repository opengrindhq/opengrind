You are given a list of whole numbers, `nums`, and a block size `k`. Look at every block of `k` neighbouring values, reading from left to right.

A block scores its largest value if every value in it is exactly one more than the value before it. Otherwise the block scores `-1`. A repeated value is not one more than the value before it, and a block of a single value scores that value.

Return the score of every block, in order from left to right. There are `n - k + 1` blocks.

## Constraints

- `1 <= k <= nums.length <= 500`
- `1 <= nums[i] <= 10^5`
