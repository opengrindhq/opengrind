You are given an array of integers `nums`. Count the pairs of positions `i` and `j`, with `i < j`, that pass the test below.

For a pair, let `x = nums[i]` and `y = nums[j]`. The pair passes when both of these hold:

- `min(|x - y|, |x + y|) <= min(|x|, |y|)`
- `max(|x - y|, |x + y|) >= max(|x|, |y|)`

Here `|x|` is the absolute value of `x`: its distance from 0. Values can repeat, and pairs at different positions are counted separately.

<figure data-figure="question"></figure>

Return the number of pairs that pass, or 0 if none do. It can be too large for a 32-bit integer.

## Constraints

- `2 <= nums.length <= 10^5`
- `-10^9 <= nums[i] <= 10^9`
