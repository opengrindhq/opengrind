A binary string is made only of `0` and `1` characters. Cut a binary string `s` into three non-empty pieces, one after another, so that the pieces `s1`, `s2` and `s3` join back into `s`.

Two cuts are different when they fall at different places in `s`. Count the ways to make such a cut where all three pieces hold the same number of `1` characters.

Return that count modulo `10^9 + 7`.

## Constraints

- `3 <= s.length <= 10^5`
- `s[i]` is `'0'` or `'1'`
