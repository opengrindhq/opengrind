A message is written as a string of digits. Each letter has a code: A is 1, B is 2, and so on up to Z, which is 26.

Cut the whole string into pieces so that every piece is a letter's code. A piece is one or two digits, from 1 to 26, with no leading zero: `6` is a piece, but `06` and `0` are not.

<figure data-figure="question"></figure>

Given a string `s` of digits, return how many different cuts there are. Return 0 if no cut works.

Every test's answer fits in a 32-bit signed integer.

## Constraints

- `1 <= s.length <= 100`
- `s` holds only the digits 0 to 9, and a 0 can be anywhere.
