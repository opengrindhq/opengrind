You are given two strings: a text `s` and a template `p`. The template has one wildcard, a single `*`.

Picture the wildcard as a gap that can be filled by any text, including an empty one. Filling the gap turns the template into a fixed string. Your job is to decide whether that fixed string can be found somewhere inside `s`.

Return `true` if it can, and `false` if no filling of the gap makes it appear in `s`.

## Constraints

- `1 <= s.length <= 50`
- `1 <= p.length <= 50`
- `s` contains only lowercase English letters.
- `p` contains only lowercase English letters and exactly one `*`.
