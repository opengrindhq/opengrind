You are given a binary string `s`: every character is `0` or `1`.

<figure data-figure="question"></figure>

Cut `s` in two places to make three pieces. No piece may be empty, and all three must hold the same number of `1` characters. That number may be zero.

Two ways are different if at least one cut falls in a different place. Return the number of ways to cut `s`, modulo `10^9 + 7`. If there is no way, return 0.

## Constraints

- `3 <= s.length <= 10^5`
- `s[i]` is `'0'` or `'1'`
