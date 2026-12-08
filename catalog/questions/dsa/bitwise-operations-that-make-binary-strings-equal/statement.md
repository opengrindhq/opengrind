Two binary strings, `s` and `target`, have the same length `n`. One move takes two different positions `i` and `j` and updates both at once, using their values from before the move:

- position `i` becomes `s[i]` OR `s[j]`;
- position `j` becomes `s[i]` XOR `s[j]`.

Either position may be the smaller one. Moves can be repeated any number of times, including none. Return `true` if some sequence of moves turns `s` into `target`, and `false` otherwise.

## Constraints

- `n == s.length == target.length`
- `2 <= n <= 10^5`
- `s` and `target` contain only the characters `0` and `1`.
