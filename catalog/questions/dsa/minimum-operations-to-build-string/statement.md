You start with an empty string. You may make two kinds of moves.

Append: add one lowercase letter to the end of the current string.
Double: copy the current string and join the copy to its end. If the current string is `T`, it becomes `TT`.

Given a string `s`, return the fewest moves that build exactly `s`.

## Constraints

- `1 <= len(s) <= 10^5`
- `s` contains only lowercase English letters
