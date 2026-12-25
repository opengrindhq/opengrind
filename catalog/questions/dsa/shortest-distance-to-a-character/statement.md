You are given a string `s` and a letter `c` that appears in it at least once.

The distance between two positions is the difference of their indices, so positions 2 and 5 are 3 apart. For each position in `s`, find the distance to the closest copy of `c`. A position that holds `c` has distance 0.

<figure data-figure="question"></figure>

Return the distances as a list, one for each position, in the order of the string.

## Constraints

- `1 <= s.length <= 10^4`
- `s` consists only of lowercase English letters.
- `c` is a lowercase English letter.
- `c` occurs at least once in `s`.
