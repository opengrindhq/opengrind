There are `n` cities, numbered from `0` to `n - 1`, joined by one-way flights. `flights[i] = [from, to, price]` is a flight from city `from` to city `to` that costs `price`. For any two cities there is at most one flight in each direction.

You start in city `src` and want to reach city `dst`. A stop is a city you pass through on the way, so `src` and `dst` don't count. A single direct flight makes no stops.

<figure data-figure="question"></figure>

Return the lowest total price of a trip from `src` to `dst` with at most `k` stops. If there is no such trip, return `-1`.

## Constraints

- `2 <= n <= 100`
- `0 <= flights.length <= n * (n - 1) / 2`
- `flights[i].length == 3`
- `0 <= from, to < n`, and `from != to`
- `1 <= price <= 10^4`
- `0 <= src, dst, k < n`
- `src != dst`
