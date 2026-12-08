A base segment is a string of exactly `segmentSize` lowercase letters. Writing it out `k` times in a row gives a string of length `k * segmentSize`. A base segment covers `missingData` with `k` copies when, for every letter, that long string has at least as many copies of the letter as `missingData` has.

Find the fewest copies `k` that any base segment needs to cover `missingData`. Among all base segments that cover it with that many copies, return the lexicographically smallest one. If no base segment can cover `missingData`, return the string `-1`.

## Constraints

- `1 <= segmentSize <= 10^5`
- `1 <= missingData.length <= 10^5`
- `missingData` contains only lowercase English letters
