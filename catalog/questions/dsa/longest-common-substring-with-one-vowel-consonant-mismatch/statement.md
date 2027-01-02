You are given two strings, `s` and `t`. A match is a substring of `s` and a substring of `t` with the same length, compared letter by letter. A substring is a run of neighbouring letters.

In a match, every position must hold two equal letters, except for at most one position. At that one position, the letters must be of the same kind: both vowels or both consonants. The vowels are `a`, `e`, `i`, `o` and `u`. Every other letter is a consonant, `y` included.

So `a` against `e` may be the one mismatch, and so may `b` against `d`. But `a` against `b` can never be in a match.

Return the length of the longest match. If there is none, return 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= len(s) <= 1000`
- `1 <= len(t) <= 1000`
- `s` and `t` contain only lowercase English letters.
