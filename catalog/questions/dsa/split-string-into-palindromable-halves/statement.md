You are given a string `s` of lowercase English letters. Cut it once into a left piece and a right piece. Neither piece may be empty, and the letters stay in order.

A piece is good when at most two different letters appear an odd number of times in it. Letters that appear an even number of times are ignored.

<figure data-figure="question"></figure>

Return `true` if at least one cut makes both pieces good. Otherwise return `false`.

## Constraints

- `2 <= len(s) <= 10^5`
- `s` contains only the letters `a` to `z`
