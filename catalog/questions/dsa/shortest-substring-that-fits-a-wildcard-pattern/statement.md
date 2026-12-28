You are given a text `s` and a pattern `p`. The pattern contains exactly two stars, `*`. Each star can stand for any run of letters, including none at all. The other letters of the pattern stand for themselves.

The stars cut `p` into three pieces: the letters before the first star, the letters between the stars, and the letters after the second star. Any of these pieces can be empty.

A substring of `s`, a run of letters that sit side by side, fits the pattern when it reads as the first piece, any run of letters, the middle piece, any run of letters, then the last piece. No letter of `s` can belong to two pieces.

<figure data-figure="question"></figure>

Return the length of the shortest substring of `s` that fits `p`, or `-1` if none fits. The pattern `**` fits the empty substring, so the answer can be 0.

## Constraints

- `1 <= s.length <= 10^5`
- `2 <= p.length <= 10^5`
- `s` contains only lowercase English letters.
- `p` contains only lowercase English letters and exactly two `*` characters.
