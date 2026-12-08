You are given a string `s` made of lowercase letters, and a list of index pairs. A pair `[a, b]` means the letters at positions `a` and `b` may trade places. Any pair can be used as many times as you like, and trades can be chained: if one trade and then another is possible, both can be done.

Return the smallest string, compared letter by letter from the left, that `s` can be turned into.

## Constraints

- `1 <= s.length <= 10^5`
- `0 <= pairs.length <= 10^5`
- `0 <= pairs[i][0], pairs[i][1] < s.length`
- `s` contains only lowercase English letters.
