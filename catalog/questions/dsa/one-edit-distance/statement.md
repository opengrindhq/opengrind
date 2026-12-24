You are given two strings, `s` and `t`. Return `true` if exactly one edit turns `s` into `t`, and `false` otherwise.

One edit is one of these:

- insert one character anywhere in `s`,
- delete one character from `s`,
- replace one character of `s` with a different one.

<figure data-figure="question"></figure>

Equal strings need no edit, so for them the answer is `false`. Uppercase and lowercase letters are different characters.

## Constraints

- `0 <= s.length, t.length <= 10^4`
- `s` and `t` contain only uppercase letters, lowercase letters and digits.
