A tree grows apples for `n` days, numbered from 0. On day `i` it grows `apples[i]` apples, and they stay good for `days[i]` days. You can eat them from day `i` to day `i + days[i] - 1`. On day `i + days[i]` they rot, and you can't eat them any more.

On some days nothing grows. Then `apples[i]` and `days[i]` are both 0.

<figure data-figure="question"></figure>

You eat at most one apple a day. You can go on eating after the last growing day, as long as you have good apples.

Return the largest number of apples you can eat.

## Constraints

- `n == apples.length == days.length`
- `1 <= n <= 2 * 10^4`
- `0 <= apples[i], days[i] <= 2 * 10^4`
- `days[i] == 0` if and only if `apples[i] == 0`
