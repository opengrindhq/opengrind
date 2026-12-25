You are given a string `s` and a list of integers `indices` of the same length. Positions are counted from 0.

The letter at position `i` of `s` moves to position `indices[i]` of a new string. All the values in `indices` are different, so every position of the new string receives exactly one letter.

<figure data-figure="question"></figure>

Return the new string.

## Constraints

- `s.length == indices.length == n`
- `1 <= n <= 100`
- `s` contains only lowercase English letters.
- `0 <= indices[i] < n`
- All values in `indices` are different.
