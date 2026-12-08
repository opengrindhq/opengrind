There are `n` children standing in a line, numbered from `0` to `n - 1` from left to right.

The ball begins in the hands of child `0`, and it is moving rightward. One pass happens every second: whoever has the ball hands it to a neighbour, continuing in the current direction. Upon arriving at child `0` or child `n - 1`, the ball's heading flips, so the next pass goes the opposite way.

Return the number of the child holding the ball after `k` seconds.

## Constraints

- `2 <= n <= 50`
- `1 <= k <= 50`
