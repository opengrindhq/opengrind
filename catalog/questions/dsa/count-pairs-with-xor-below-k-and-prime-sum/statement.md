You are given a list of integers `nums` and an integer `k`.

Count the pairs of positions `i < j` that pass both rules:

- the XOR of `nums[i]` and `nums[j]` is less than `k`
- the sum `nums[i] + nums[j]` is a prime number

Return that count.

<figure data-figure="question"></figure>

The XOR of two numbers has a 1 in each binary place where they differ. For example, 6 is `110` and 7 is `111`, so their XOR is `001`, which is 1.

Values can repeat. Two positions with equal values are different positions, so they form a pair too.

## Constraints

- `1 <= nums.length <= 2000`
- `0 <= nums[i] <= 1000`
- `0 <= k <= 2048`
