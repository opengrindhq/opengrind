Two players share a pool of whole numbers from 1 up to `max_choosable_integer`. They take turns. On a turn, the player picks one number from the pool that has not been picked yet and adds it to a running total. A number, once picked, is out of the pool for good.

The first player to make the running total reach `desired_total` or more wins.

Both players play as well as they can. Return `true` if the first player can force a win, and `false` otherwise.

A target of `0` is already reached by the first pick, so the first player wins. If every number has been picked and nobody has reached the target, the first player has not won, so the answer is `false`.

## Constraints

- `1 <= max_choosable_integer <= 20`
- `0 <= desired_total <= 300`
