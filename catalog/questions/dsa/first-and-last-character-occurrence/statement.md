You are given a string `s` and a single character `c`. Find where `c` first and last appears in `s`. Positions count from 0.

<figure data-figure="question"></figure>

- If `c` appears in `s`, return a list of two numbers: the position of its first appearance, then the position of its last. If it appears only once, both numbers are the same.
- If `c` does not appear, return an empty list.

Upper and lower case are different characters, so `A` does not match `a`.

## Constraints

- `0 <= len(s) <= 10^5`, so `s` can be empty
- `c` is exactly one ASCII character, and it can be a space
- `s` can hold spaces and letters outside ASCII, but no emoji: every character is a single 16-bit character, so a position is simply the character's place in the string
