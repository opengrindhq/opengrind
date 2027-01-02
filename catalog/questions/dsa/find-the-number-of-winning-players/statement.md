A game has `n` players, numbered from 0 to `n - 1`. Each entry of `pick` is a pair `[player, color]`: that player took one ball of that color. The same pair can appear many times, once for each ball.

Player `i` wins when they hold more than `i` balls of a single color. So player 0 needs one ball, player 1 needs two balls of one color, player 2 needs three, and so on.

<figure data-figure="question"></figure>

Return how many players win. Any number of them can, even none.

## Constraints

- `2 <= n <= 10`
- `1 <= pick.length <= 100`
- `pick[i].length == 2`
- `0 <= pick[i][0] <= n - 1`
- `0 <= pick[i][1] <= 10`
