You get a string `s`, a whole number `k`, a lowercase letter `letter`, and a whole number `repetition`.

A candidate answer is a string of exactly `k` characters that you can read from `s` by keeping some characters and dropping others, without changing their order. A candidate is valid when `letter` appears in it at least `repetition` times.

Return the valid candidate that comes first in dictionary order. Two strings are compared at the first position where they differ, and the one with the earlier letter in the alphabet comes first. The input always contains enough copies of `letter` for a valid candidate to exist.

## Constraints

- `1 <= repetition <= k <= s.length <= 5 * 10^4`
- `s` contains only lowercase English letters.
- `letter` is one lowercase English letter that appears in `s` at least `repetition` times.
