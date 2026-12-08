You are given two strings `a` and `b` of the same length `n`, made of lowercase English letters, and an integer `k`. You may change `a` using two kinds of operation, in any order, as many times as you like:

1. Swap two neighbouring characters of `a`.
2. Pick `k` neighbouring characters of `a` that are all the same letter `x`, where `x` is not `z`. Replace each of them with the letter after `x`.

Return `true` if `a` can be turned into `b`, and `false` otherwise.

## Constraints

- `1 <= n <= 10^5`, where `n` is the length of both `a` and `b`
- `1 <= k <= n`
- `a` and `b` contain only lowercase English letters
