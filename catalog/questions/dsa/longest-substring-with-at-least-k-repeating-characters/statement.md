You get a string `s` and an integer `k`. A substring is a run of neighbouring letters taken from `s`; the whole string counts as one.

A substring qualifies when every letter that appears in it appears there at least `k` times. A letter that isn't in the substring doesn't matter.

Return the length of the longest substring that qualifies, or `0` when none does.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 10^4`
- `s` contains only lowercase English letters
- `1 <= k <= 10^5`
