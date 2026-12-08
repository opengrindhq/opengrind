Picture a set of stations joined by one-way links. Station `i` carries the number `values[i]`. A link `[u, v]` lets you travel from station `u` to station `v` only.

Pick any station to set out from. You may make at most `k` trips along links. The station you are standing at adds its number to a running tally, the station you begin at included, and every later arrival there adds that number again. Making no trips at all is permitted.

Return the largest tally achievable. Parallel links and links that loop back to their own station are both allowed.

The arguments are `values` (the numbers per station), `edges` (the links as pairs), and `k` (the most trips allowed).

## Constraints

- `1 <= values.length <= 100`
- `0 <= edges.length <= 1000`
- each edge is `[u, v]` with `0 <= u, v < values.length`
- `0 <= k <= 1000`
- `-10^4 <= values[i] <= 10^4`
