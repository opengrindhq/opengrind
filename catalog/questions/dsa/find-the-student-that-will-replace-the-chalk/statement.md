A class has `n` students, numbered from `0` to `n - 1`. They take turns at the board, starting with student `0`. After student `n - 1`, it is student `0`'s turn again, and the class keeps going round.

The class starts with `k` pieces of chalk. On each turn, student `i` uses `chalk[i]` pieces. But if fewer than `chalk[i]` pieces are left, student `i` must replace the chalk, and the turns stop there.

<figure data-figure="question"></figure>

Return the number of the student who must replace the chalk.

## Constraints

- `n == chalk.length`
- `1 <= n <= 10^5`
- `1 <= chalk[i] <= 10^5`
- `1 <= k <= 10^9`
