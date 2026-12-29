You are given a string `s` of lowercase letters and an integer `m`. You may remove at most `m` characters from `s`, from any positions.

For each letter still in the string, count how many times it appears and square that count. The cost is the sum of these squares. An empty string costs 0.

<figure data-figure="question"></figure>

Return the smallest cost you can reach.

## Constraints

- `1 <= len(s) <= 10^5`
- `s` contains only the lowercase letters `a` to `z`
- `0 <= m <= 10^5`, so `m` can be larger than the length of `s`
- The answer can be larger than a 32-bit integer holds.
