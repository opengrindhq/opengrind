You are given a string `s` made only of the characters `0` and `1`.

A string is alternating when no two neighbouring characters are equal. So `0101` and `10` are alternating, while `0100` is not. A string of one character is always alternating.

In one move you may swap the characters at any two positions, even when the positions are far apart.

Return the fewest moves that turn `s` into an alternating string. If it already is one, return `0`. If no moves can make it alternating, return `-1`.

The picture shows the string of the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 1000`
- `s[i]` is `'0'` or `'1'`.
