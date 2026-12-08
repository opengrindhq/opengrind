A special apple tree grows apples on each of the first `n` days. Days are numbered from 0. On day `i` the tree grows `apples[i]` apples. Those apples stay good for `days[i]` days: you can eat them on days `i` up to `i + days[i] - 1`, and they rot on day `i + days[i]`. A day with no growth has `apples[i] == 0` and `days[i] == 0`.

You want to keep the doctor away, so you eat at most one apple a day. Eating does not have to stop after day `n - 1`, as long as apples are still good. Rotten apples cannot be eaten.

Return the largest number of apples you can eat.

## Constraints

- `n == apples.length == days.length`
- `1 <= n <= 2 * 10^4`
- `0 <= apples[i], days[i] <= 2 * 10^4`
- `days[i] == 0` if and only if `apples[i] == 0`
