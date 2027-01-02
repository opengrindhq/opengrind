A binary string is good when it has as many `1`s as `0`s and, reading from the left, the `0`s never outnumber the `1`s. So `10` and `1100` are good, and `0110` is not.

You are given a good string `s`. In one move, pick two non-empty good pieces of `s` that touch, the second starting right where the first ends, and swap them.

<figure data-figure="question"></figure>

Return the largest string you can reach with any number of moves, including none. To compare two strings, find the first place where they differ: the one with a `1` there is larger.

## Constraints

- `1 <= s.length <= 50`
- `s[i]` is either `0` or `1`.
- `s` is good.
