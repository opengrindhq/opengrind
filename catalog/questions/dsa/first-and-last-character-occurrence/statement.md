You are given a string `s` and a single character `c`. Find where `c` first and last appears in `s`. Positions are 0-based.

If `c` appears in `s`, return a list with two numbers: the position of its first appearance, then the position of its last one. If `c` does not appear at all, return an empty list.

Matching is case-sensitive, so `A` does not match `a`.

## Constraints

- `0 <= len(s) <= 10^5`
- `c` is exactly one character
- `s` can hold spaces and letters outside ASCII, but every character is a single 16-bit character (no emoji), so a position is simply the character's place in the string
