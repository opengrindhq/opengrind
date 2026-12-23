You are given a string `s` of lowercase English letters, and three integers: `max_letters`, `min_size` and `max_size`.

A piece of `s` is a run of consecutive characters. A piece is allowed when both of these hold:

- It uses at most `max_letters` different letters.
- Its length is from `min_size` to `max_size`, both included.

Return how many times the most frequent allowed piece appears in `s`. If no piece is allowed, return `0`.

Copies of a piece may overlap: in `xxx`, the piece `xx` appears twice.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 10^5`
- `1 <= max_letters <= 26`
- `1 <= min_size <= max_size <= min(26, s.length)`
- `s` consists of lowercase English letters only.
