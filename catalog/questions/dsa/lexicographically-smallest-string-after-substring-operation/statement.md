You are given a string `s` of lowercase English letters. You must make exactly one change.

To make the change, choose any non-empty run of neighbouring letters. Replace each letter in the run with the one before it in the alphabet: `b` becomes `a`, `c` becomes `b`, and so on. An `a` becomes `z`.

<figure data-figure="question"></figure>

Return the smallest string, in dictionary order, that you can get with that one change.

## Constraints

- `1 <= s.length <= 3 * 10^5`
- `s` consists of lowercase English letters only.
