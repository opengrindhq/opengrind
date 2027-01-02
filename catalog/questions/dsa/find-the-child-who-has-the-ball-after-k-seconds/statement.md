There are `n` children standing in a line, numbered from `0` to `n - 1`. At second `0`, child `0` has the ball.

Every second, the child with the ball passes it to the next child in the line. It goes toward child `n - 1` first. Each time it reaches an end of the line, child `n - 1` or child `0`, it turns around and goes back the other way.

<figure data-figure="question"></figure>

Return the number of the child who has the ball after `k` seconds.

## Constraints

- `2 <= n <= 50`
- `1 <= k <= 50`
