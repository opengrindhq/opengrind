Two players share a pool that holds each whole number from 1 to `max_choosable_integer` once. A running total starts at 0.

The players take turns. On a turn, a player picks a number still in the pool, takes it out for good, and adds it to the running total. The player whose pick first makes the total `desired_total` or more wins.

<figure data-figure="question"></figure>

Both players play as well as they can. Return `true` if the first player can force a win, and `false` otherwise.

- If `desired_total` is 0, the first pick already reaches it, so the first player wins.
- If the pool runs out before the total reaches the target, nobody wins, so return `false`.

## Constraints

- `1 <= max_choosable_integer <= 20`
- `0 <= desired_total <= 300`
