You are given two strings, a text `s` and a pattern `p`. The pattern contains exactly one star, `*`.

The star can stand for any run of letters, including none at all. The other letters of the pattern stand for themselves.

Return `true` if the pattern can match some substring of `s`, a run of letters that sit side by side. Return `false` if it can't. The match doesn't have to cover all of `s`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 50`
- `1 <= p.length <= 50`
- `s` contains only lowercase English letters.
- `p` contains only lowercase English letters and exactly one `*`. The star can be first, last, or the whole pattern.
