Picture a set of N sites, labelled 0 through N-1. The grid `dist` gives the cost of going directly from site i to site j. Costs need not match in both directions.

A closed circuit must begin at site 0, pass through every site precisely one time, and come back to site 0. Its total is the sum of all hops taken, the final hop home included. Report the least total any such circuit can reach. That total may exceed the range of a 32-bit signed integer.

## Constraints

- `2 <= N <= 16`, where `N` is the number of rows and columns of `dist`
- `0 <= dist[i][j] <= 10^9`
