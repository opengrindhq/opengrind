You are given two strings `s` and `t` of the same length. Return `true` if `s` can be turned into `t` by renaming its letters, and `false` otherwise.

- Every occurrence of a letter in `s` is renamed to the same letter.
- Two different letters of `s` can't be renamed to the same letter.
- A letter may be renamed to itself.

The order of the letters never changes. Every character counts as a letter here, including spaces and punctuation, and upper and lower case are different.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 50000`
- `t.length == s.length`
- Every character in `s` and `t` is an ASCII character.
