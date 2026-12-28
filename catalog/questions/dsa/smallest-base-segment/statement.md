A base segment is a string of exactly `segmentSize` lowercase letters. We write it out `k` times in a row, which gives a string of `k * segmentSize` letters. These `k` copies cover `missingData` if, for every letter, the long string has at least as many of that letter as `missingData` has. The order of the letters in `missingData` doesn't matter, and extra letters are allowed.

Find the smallest `k` for which some base segment covers `missingData`. Return the base segment that covers it with `k` copies. If several do, return the lexicographically smallest one, the one that comes first in dictionary order.

If no base segment can cover `missingData`, however many copies are used, return the string `-1`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= segmentSize <= 10^5`
- `1 <= missingData.length <= 10^5`
- `missingData` contains only lowercase English letters
