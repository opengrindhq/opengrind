A positive integer `n` is written on a board. Each day, every number `x` on the board is compared with each `i` from 1 to `n`. If `x % i` equals 1, then `i` is written on the board. `x % i` is the remainder when `x` is divided by `i`. Numbers stay on the board once written, and nothing is ever erased.

The process goes on for so long that no new number could appear after that. Return how many different integers are on the board at the end.

## Constraints

- `1 <= n <= 100`
