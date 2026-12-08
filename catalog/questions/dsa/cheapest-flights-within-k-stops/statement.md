There are `n` cities, numbered from 0 to n - 1. Each flight is one-way. A flight is given as `[from, to, price]`: it goes from city `from` to city `to` and costs `price`. Each ordered pair of cities has at most one flight.

You are given the flights, a starting city `src`, a destination city `dst` and a number `k`. Find the lowest total price of a trip from `src` to `dst` that makes at most `k` stops. A stop is a city the trip passes through on the way, which excludes `src` and `dst`. A trip with no stops is a single flight.

Return the lowest price, or `-1` if no trip meets these rules.

## Constraints

- `1 <= n <= 100`
- `0 <= flights.length <= n * (n - 1) / 2`
- `flights[i].length == 3`
- `0 <= from, to < n`, and `from != to`
- `1 <= price <= 10^4`
- `0 <= src, dst, k < n`
- `src != dst`
