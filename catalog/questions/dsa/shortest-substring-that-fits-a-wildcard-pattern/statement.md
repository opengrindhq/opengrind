You are given a text `s` and a pattern `p`. The pattern contains exactly two `*` characters. Cutting `p` at those stars leaves three pieces: the letters before the first star, the letters between the two stars, and the letters after the second star. Each star stands for any run of letters, and that run can be empty.

A substring of `s` fits the pattern when it reads as the first piece, then any run of letters, then the middle piece, then any run of letters, then the last piece, in that order.

Return the length of the shortest substring of `s` that fits `p`, or -1 if no substring fits. A pattern such as `**` fits the empty substring, so the answer can be 0.

## Constraints

- `1 <= s.length <= 10^5`
- `2 <= p.length <= 10^5`
- `s` contains only lowercase English letters
- `p` contains only lowercase English letters and exactly two `*` characters
