You are given two strings, `s1` and `s2`. Find the shortest piece of `s1` that contains `s2` as a subsequence.

- A piece is a run of letters that sit next to each other in `s1`.
- It contains `s2` as a subsequence when all the letters of `s2` appear in it in the same order. Other letters may sit between them.

<figure data-figure="question"></figure>

Return that piece. If several pieces are equally short, return the one that starts furthest left. If no piece contains `s2` this way, return the empty string `""`.

A letter that appears twice in `s2` must be matched by two different letters of `s1`. `s2` may be longer than `s1`.

## Constraints

- `1 <= s1.length <= 2 * 10^4`
- `1 <= s2.length <= 100`
- `s1` and `s2` contain only lowercase English letters.
