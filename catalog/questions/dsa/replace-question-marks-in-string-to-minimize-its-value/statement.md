You are given a string `s` of lowercase English letters and `?` characters. Replace every `?` with a lowercase letter.

In the finished string, each position costs the number of earlier positions that hold the same letter. The **penalty** of the string is the sum of these costs.

<figure data-figure="question"></figure>

Return the finished string with the smallest penalty. If several strings tie, return the lexicographically smallest one, the one that comes first in alphabetical order.

## Constraints

- `1 <= s.length <= 10^5`
- `s` consists only of lowercase English letters and `?`. It may have no `?` at all.
