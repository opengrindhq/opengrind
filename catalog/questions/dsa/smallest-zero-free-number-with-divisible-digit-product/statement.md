You are given a string `num`, which spells a positive integer, and an integer `t`.

A number is **zero-free** when none of its digits is `0`. Its **digit product** is all of its digits multiplied together. For example, `3914` is zero-free, and its digit product is `3 * 9 * 1 * 4 = 108`.

Find the smallest zero-free number that is at least `num` and whose digit product is divisible by `t`. Return it as a string. It may have more digits than `num`. If no such number exists, return `"-1"`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= num.length <= 2 * 10^5`
- `num` contains only the digits `0` to `9`, and does not start with `0`.
- `1 <= t <= 10^14`
