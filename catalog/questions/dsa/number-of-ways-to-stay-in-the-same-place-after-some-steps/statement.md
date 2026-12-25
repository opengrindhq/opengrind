A pointer starts on cell `0` of a row of `arr_len` cells, numbered from `0`. At each step it moves one cell left, moves one cell right, or stays where it is. It may never leave the row.

Count the ways to make exactly `steps` steps and finish on cell `0`. Two ways are different if they make a different move at some step.

The count can be very large, so return it modulo `10^9 + 7`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= steps <= 500`
- `1 <= arr_len <= 10^6`
