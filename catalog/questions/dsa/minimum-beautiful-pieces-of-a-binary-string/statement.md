A binary string is beautiful when it has no leading zero and its value is a power of 5. For example, `1` is 5 to the power 0, `101` is 5, and `11001` is 25.

Cut `s` into one or more pieces. Every piece is a contiguous part of `s`, and every piece must be beautiful. Return the fewest pieces you can use, or -1 when no cut into beautiful pieces exists.

## Constraints

- `1 <= s.length <= 15`
- `s[i]` is `0` or `1`.
