You are given two binary strings, `s` and `target`, of the same length. You may change `s` with moves.

One move picks two different positions, `i` and `j`, in either order. Both change at once, using their values from before the move:

- `s[i]` becomes `s[i]` OR `s[j]`: 1 if at least one of the two was 1, else 0.
- `s[j]` becomes `s[i]` XOR `s[j]`: 1 if exactly one of the two was 1, else 0.

<figure data-figure="question"></figure>

You may make any number of moves, including none. Return `true` if some sequence of moves turns `s` into `target`, and `false` if none does.

## Constraints

- `n == s.length == target.length`
- `2 <= n <= 10^5`
- `s` and `target` contain only the characters `0` and `1`.
