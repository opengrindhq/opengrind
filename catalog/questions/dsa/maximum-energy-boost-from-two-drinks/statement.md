You have two energy drinks, A and B, and a plan for `n` hours numbered from 0. In hour `i`, drinking A adds `energy_drink_a[i]` to your energy, and drinking B adds `energy_drink_b[i]`. In each hour you drink at most one of them.

Staying on the same drink costs nothing. Switching to the other drink does: if your last drink was A in hour `i`, hour `i + 1` gives no energy, so the earliest you can drink B is hour `i + 2`. The same holds the other way round. You may start with either drink.

Return the largest total energy you can gain over the `n` hours.

## Constraints

- `n == energy_drink_a.length == energy_drink_b.length`
- `3 <= n <= 10^5`
- `1 <= energy_drink_a[i], energy_drink_b[i] <= 10^5`
