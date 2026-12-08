You are given a string `s` made only of the characters `0` and `1`.

A string is alternating when no two neighbouring characters are equal. So `0101` and `10` are alternating, while `0100` is not.

In one move you may swap the characters at any two positions, even when the positions are far apart.

Return the fewest moves that turn `s` into an alternating string. If no alternating string can be reached, return `-1`.

## Constraints

- `1 <= s.length <= 1000`
- `s[i]` is `'0'` or `'1'`.
