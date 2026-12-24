A phone keypad has the digits 1, 2, 3 in its top row, then 4, 5, 6, then 7, 8, 9. The digit 0 sits alone below 8. The two bottom corners hold no digit.

A chess knight stands on one digit. It jumps in an L shape: two keys in one direction and one key across. Every jump must land on a digit. The picture shows the three jumps it can make from 4.

<figure data-figure="question"></figure>

The knight starts on any digit, including 0 and 5, then makes `n - 1` jumps. The digits it stands on, in order and starting with the first, form a dialed number of length `n`. The knight may stand on a digit more than once.

Given `n`, return how many different dialed numbers of length `n` there are, modulo 10^9 + 7.

## Constraints

- `1 <= n <= 5000`
