You are given a string `s` made of digits. Keep working on it in rounds until only two digits are left.

In each round, look at every pair of neighbouring digits, starting from the left. Add the two digits and keep only the last digit of the sum. Those new digits, in the same order, form the string for the next round.

Return `true` if the two digits left at the end are equal, and `false` otherwise.

## Constraints

- `3 <= s.length <= 100`
- `s` contains only the digits `0` to `9`.
