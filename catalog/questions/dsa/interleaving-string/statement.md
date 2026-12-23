You are given three strings `s1`, `s2` and `s3`. Decide whether `s3` can be made by weaving `s1` and `s2` together.

A weave uses every letter of `s1` and every letter of `s2` exactly once, and nothing else. The letters of each string stay in their original order. Letters from the other string may come between them.

The picture below shows the three strings of the first example.

<figure data-figure="question"></figure>

Return `true` if `s3` is a weave of `s1` and `s2`, and `false` otherwise. Any of the strings can be empty. Two empty strings weave into an empty string.

## Constraints

- `0 <= s1.length, s2.length <= 100`
- `0 <= s3.length <= 200`
- `s1`, `s2` and `s3` contain only lowercase English letters.
