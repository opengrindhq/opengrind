There are `n` players, numbered 0 to `n - 1`. Player `i` always passes the ball to player `receiver[i]`. A player may pass the ball to themselves, and several players may pass to the same player.

You choose a starting player `x`. The ball is then passed `k` times: `x` passes to `receiver[x]`, that player passes to the player after them, and so on. The ball is held by `x` first and then by each player who receives it, so `k + 1` players hold the ball in total.

The score of a starting player is the sum of the numbers of all the players who hold the ball. A player who holds it more than once adds their number each time.

Return the highest score that any starting player can reach.

## Constraints

- `1 <= receiver.length == n <= 10^5`
- `0 <= receiver[i] <= n - 1`
- `1 <= k <= 10^10`
