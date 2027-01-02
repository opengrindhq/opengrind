You are given a string `s` of lowercase letters. Cut it into one or more pieces. A piece is a run of neighbouring letters, and the pieces in order must make up all of `s`.

A piece is balanced when every letter that appears in it appears the same number of times. So `abab` is balanced, with two `a`s and two `b`s, but `aab` is not. A single letter is always balanced.

Return the fewest pieces you can cut `s` into so that every piece is balanced.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 1000`
- `s` contains only lowercase English letters.
