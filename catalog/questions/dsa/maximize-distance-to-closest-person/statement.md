A row has `n` seats numbered from `0` to `n - 1`. Each seat is either empty (`0`) or taken by a person (`1`). The row always has some empty seats and some taken seats.

Sam wants to sit in an empty seat. The distance between two seats is the difference of their numbers. Sam's score for a seat is its distance to the nearest person already in the row.

Find the empty seat with the largest score, and return that score.

## Constraints

- `2 <= seats.length <= 2 * 10^4`
- `seats[i]` is `0` or `1`.
- The row has at least one empty seat.
- The row has at least one taken seat.
