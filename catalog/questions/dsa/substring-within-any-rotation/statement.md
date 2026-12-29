You are given two strings, `s` and `t`. Return `true` if `t` is a substring of at least one rotation of `s`, and `false` if it isn't.

A rotation of `s` moves some of its first letters, in order, to the end. Moving none counts too, so the rotations of `abc` are `abc`, `bca` and `cab`. A substring is a run of neighbouring letters inside a string.

`t` may be shorter than `s`, the same length or longer.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 10^5`
- `1 <= t.length <= 10^5`
- `s` and `t` contain only lowercase English letters.
