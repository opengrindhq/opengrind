You are given a string `s` of lowercase letters and a list `pairs`. Each entry `[a, b]` holds two positions in `s`, counted from 0, whose letters may trade places.

You may use the pairs in any order, and each one as many times as you like, or not at all. Return the smallest string you can make. All the strings have the same length, so the smallest is the one that comes first in alphabetical order.

If `pairs` is empty, `s` stays as it is. A pair may be listed more than once, and may name the same position twice, which does nothing.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 10^5`
- `0 <= pairs.length <= 10^5`
- `0 <= pairs[i][0], pairs[i][1] < s.length`
- `s` contains only lowercase English letters.
