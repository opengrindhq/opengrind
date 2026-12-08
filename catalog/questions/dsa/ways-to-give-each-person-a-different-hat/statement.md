There are `n` people and 40 hats, numbered from 1 to 40. Person `i` is willing to wear only the hats listed in `hats[i]`.

Count the ways to give every person exactly one hat from their own list, so that no two people wear the same hat. Return the count modulo `10^9 + 7`.

## Constraints

- `n == hats.length`
- `1 <= n <= 10`
- `1 <= hats[i].length <= 40`
- `1 <= hats[i][j] <= 40`
- Each `hats[i]` holds distinct integers.
