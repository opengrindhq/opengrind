Given an array of integers `nums`, count the pairs of positions `i` and `j` with `i < j`. For each pair, let `x = nums[i]` and `y = nums[j]`. The pair counts when both of these hold:

- `min(|x - y|, |x + y|) <= min(|x|, |y|)`
- `max(|x - y|, |x + y|) >= max(|x|, |y|)`

Return the number of pairs that count. The answer can be larger than a 32-bit integer.

## Constraints

- `2 <= nums.length <= 10^5`
- `-10^9 <= nums[i] <= 10^9`
