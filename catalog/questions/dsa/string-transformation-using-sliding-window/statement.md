You are given a string `s` of lowercase letters and an integer `k`.

Build a new string by repeating this step until `s` is empty:

- Look at the first `k` characters still left in `s`. Remove the smallest of them from `s` and add it to the end of the new string. If the smallest letter appears there more than once, remove its first copy.

When fewer than `k` characters are left, add them to the new string in sorted order and stop.

<figure data-figure="question"></figure>

Return the new string.

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only the lowercase letters `a` to `z`
- `1 <= k <= 10^5`, so `k` may be larger than the length of `s`
