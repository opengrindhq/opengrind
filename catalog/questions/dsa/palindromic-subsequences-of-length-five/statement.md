You are given a string `s` made only of digits. Count the subsequences of length 5 that read the same forwards and backwards.

A subsequence keeps the order of the characters of `s` but may skip any of them. Two subsequences count as different when they use different positions in `s`, even if they spell the same digits.

Return the count modulo `10^9 + 7`.

## Constraints

- `1 <= s.length <= 10^4`
- `s` consists of digits only
