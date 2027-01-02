You are given a string `s` of lowercase letters.

A string is good when every letter that appears in it appears the same number of times. Letters that do not appear at all are ignored.

In one operation you may do any one of these:

- Delete one character.
- Insert one letter at any position.
- Change one character to the next letter of the alphabet. A `z` cannot be changed.

Return the fewest operations needed to make `s` good. If it is already good, return `0`.

<figure data-figure="question"></figure>

## Constraints

- `3 <= s.length <= 20,000`
- `s` contains only lowercase English letters.
