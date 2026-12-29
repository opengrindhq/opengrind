A binary string holds only the digits `0` and `1`. It is **beautiful** when both of these are true:

- It starts with `1`, so it has no leading zero.
- Read as a binary number, its value is a power of 5: 1, 5, 25, 125 and so on.

You are given a binary string `s`. Cut it into one or more pieces, side by side, that together use every digit. Every piece must be beautiful.

<figure data-figure="question"></figure>

Return the fewest pieces you can use. If no cut makes every piece beautiful, return `-1`.

## Constraints

- `1 <= s.length <= 15`
- `s[i]` is `0` or `1`.
