You are given a string `s` made of lowercase English letters and `?` characters.

Replace every `?` with a lowercase letter. Once all replacements are made, give each position `i` a cost: the number of earlier positions that hold the same letter as position `i`. The penalty of the string is the sum of all these costs.

Return the string with the smallest possible penalty. If several strings reach that smallest penalty, return the lexicographically smallest of them.

## Constraints

- `1 <= s.length <= 10^5`
- `s` consists only of lowercase English letters and `?`.
