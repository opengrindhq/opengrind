You are given a string `s` in which every letter is `0` or `1`, and an integer `k`.

In one operation, choose any `k` neighbouring letters of `s` and flip each of them: `0` becomes `1`, and `1` becomes `0`. You may do any number of operations, including none, and choose the same place more than once.

Count the different strings you can end up with. The original `s` is one of them.

Return the count modulo `10^9 + 7`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= k <= s.length <= 10^5`
- `s[i]` is `0` or `1`.
