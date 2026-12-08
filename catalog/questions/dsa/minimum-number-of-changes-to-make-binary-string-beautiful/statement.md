You are given a binary string `s` of even length.

A binary string is called beautiful if it can be split into one or more non-overlapping substrings such that:
- Every substring has an even length.
- Every character within a single substring is identical (all `'0'`s or all `'1'`s).

You may flip any character in `s` between `'0'` and `'1'`.

Find the minimum number of character flips needed to make `s` beautiful.

## Constraints

- `2 <= s.length <= 10^5`
- `s` has an even length.
- `s[i]` is either `'0'` or `'1'`.
