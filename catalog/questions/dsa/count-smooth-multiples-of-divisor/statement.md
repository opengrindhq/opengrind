You are given two positive integers, `n` and `d`. Count the integers that meet all three rules:

- It can be written as `2^x * 3^y * 5^z`, where `x`, `y` and `z` are integers of 0 or more. So 1 qualifies, and so does 12, but 14 does not, because it needs a 7.
- It is divisible by `d`.
- It is at most `n`.

Return that count. If no integer meets the rules, return 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^9`
- `1 <= d <= 10^9`
