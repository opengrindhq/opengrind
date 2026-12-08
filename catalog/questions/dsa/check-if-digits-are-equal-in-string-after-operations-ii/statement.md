You get a string `s` of decimal digits. Shrink it in rounds until only two digits are left. In each round, every pair of neighbouring digits is replaced by one new digit: their sum, keeping only the last digit of that sum. The new digits keep their order, so each round leaves one digit fewer than the round before.

Return `true` if the two digits left at the end are equal, and `false` otherwise.

## Constraints

- `3 <= s.length <= 10^5`
- `s` contains only the digits 0 to 9.
