Take a binary string `s` with `n` characters, and a budget `num_ops` of flips.

A flip changes one character: a `0` becomes a `1`, or a `1` becomes a `0`. You may make at most `num_ops` flips.

After the flips, look at the longest stretch of equal characters in the string. Return the smallest length that this longest stretch can have.

## Constraints

- `1 <= n == s.length <= 1000`
- `s` contains only `0` and `1`.
- `0 <= num_ops <= n`
