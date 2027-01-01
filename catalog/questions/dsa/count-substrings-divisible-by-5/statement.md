You are given a string `s` of digits. A substring is one or more neighbouring characters of `s`, and it spells an integer.

Count the substrings whose integer is divisible by 5.

<figure data-figure="question"></figure>

A substring may start with zeros: `05` spells 5, and `0` and `00` both spell 0, which is divisible by 5. Two substrings that start or end at different positions count separately, even when their text is the same.

Return the count. It can be larger than a 32-bit integer holds.

## Constraints

- `1 <= s.length <= 10^5`
- each character of `s` is a digit from `'0'` to `'9'`
