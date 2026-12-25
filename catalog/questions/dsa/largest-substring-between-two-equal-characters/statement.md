You are given a string `s` of lowercase English letters. Take two positions `i` and `j`, with `i` before `j`, that hold the same letter. The characters strictly between them are the pair's gap. Its length is `j - i - 1`, so two equal letters side by side have a gap of length 0.

Return the length of the longest gap over all such pairs. If no letter appears twice, return `-1`.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 300`
- `s` contains only lowercase English letters.
