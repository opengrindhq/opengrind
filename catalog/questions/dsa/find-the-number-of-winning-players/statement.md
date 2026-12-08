A game has `n` players, numbered from 0 to `n - 1`. Each entry of `pick` is a pair `[player, color]`, meaning that player took one ball of that color. Entries are listed in the order the balls were taken.

Player `i` wins when they hold more than `i` balls of a single color. So player 0 wins with any ball, player 1 needs two balls of one color, player 2 needs three, and so on.

Return how many players win. More than one player can win.

## Constraints

- `2 <= n <= 10`
- `1 <= pick.length <= 100`
- `pick[i].length == 2`
- `0 <= pick[i][0] <= n - 1`
- `0 <= pick[i][1] <= 10`
