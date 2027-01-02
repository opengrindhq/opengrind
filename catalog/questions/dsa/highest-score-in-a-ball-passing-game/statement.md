There are `n` players, numbered 0 to `n - 1`. Player `i` always passes the ball to player `receiver[i]`. That can be player `i` again, and several players may pass to the same player.

You choose the player who starts with the ball. The ball is then passed exactly `k` times.

The score is the starting player's number plus the number of each player who receives the ball. A player who gets the ball more than once is added each time.

Return the highest score any starting player can give.

<figure data-figure="question"></figure>

## Constraints

- `1 <= receiver.length == n <= 10^5`
- `0 <= receiver[i] <= n - 1`
- `1 <= k <= 10^10`
