You are given two strings `s` and `t`. The string `t` may repeat letters. Find the shortest contiguous piece of `s` that holds at least as many copies of every letter as `t` does. Upper and lower case letters are different letters.

<figure data-figure="question"></figure>

Return that piece. If several pieces are equally short, return the one that starts furthest to the left. If no piece of `s` works, return the empty string.

## Constraints

- `1 <= s.length, t.length <= 10^5`
- `s` and `t` contain only ASCII letters, upper or lower case.
