You are given a list of integers, `nums`, and a block size `k`. A block is any `k` neighbouring values.

A block scores its largest value if every value in it, after the first, is exactly one more than the value before it. Otherwise it scores `-1`. A block of one value always scores that value.

<figure data-figure="question"></figure>

Return the score of every block, in order from left to right. There are `n - k + 1` blocks, where `n` is the length of `nums`. Values can repeat.

## Constraints

- `1 <= k <= nums.length <= 500`
- `1 <= nums[i] <= 10^5`
