Each letter has a code: A is 1, B is 2, and so on up to Z, which is 26. You are given a string `s` of digits and stars. Each star stands for one digit from 1 to 9, never 0.

To decode the string, choose a digit for every star. Then cut the whole string into pieces so that every piece is a letter's code. A piece is a number from 1 to 26 with no leading zero, so `06` and `0` are not pieces.

<figure data-figure="question"></figure>

Return how many ways there are to decode `s`. Two ways are different when a star has a different digit or the cuts are different. The count can be very large, so return it modulo 10^9 + 7. Return 0 if there is no way.

## Constraints

- `1 <= s.length <= 100,000`
- `s` holds only the digits 0 to 9 and the character `*`.
