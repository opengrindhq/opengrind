A pointer starts on cell `0` of a row of `arr_len` cells, numbered from `0`. Each step, it moves one cell to the left, moves one cell to the right, or stays where it is. It must never leave the row.

Count the ways the pointer can make exactly `steps` steps and still be on cell `0` at the end. Two ways differ if the pointer makes a different move at some step. Return the count modulo `10^9 + 7`.

## Constraints

- `1 <= steps <= 500`
- `1 <= arr_len <= 10^6`
