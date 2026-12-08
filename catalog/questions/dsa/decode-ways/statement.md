A message is written as a string of digits. Each letter has a code: A is 1, B is 2, and so on up to Z, which is 26. A string of digits can be cut into pieces in more than one way. Each piece must be a code from 1 to 26 written without a leading zero, so `6` is valid but `06` is not.

Given a string `s` of digits, return the number of ways to cut all of it into valid pieces. Return 0 if no cut works.

Every test's answer fits in a 32-bit signed integer.

## Constraints

- `1 <= s.length <= 100`
- `s` contains only the digits 0 to 9, and it may contain zeros anywhere.
