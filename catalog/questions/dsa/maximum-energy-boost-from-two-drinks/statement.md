You have two energy drinks, A and B, and a plan for `n` hours numbered from 0. Drinking A in hour `i` adds `energy_drink_a[i]` to your energy, and drinking B adds `energy_drink_b[i]`. In each hour you drink at most one of them.

You may start with either drink, and staying on it costs nothing. Switching costs an hour. If you drink A in hour `i`, the earliest you can drink B is hour `i + 2`, and you gain nothing in the hour between. The same holds from B to A.

<figure data-figure="question"></figure>

Return the largest total energy you can gain over the `n` hours.

## Constraints

- `n == energy_drink_a.length == energy_drink_b.length`
- `3 <= n <= 10^5`
- `1 <= energy_drink_a[i], energy_drink_b[i] <= 10^5`
