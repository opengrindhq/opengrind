There are `N` stations on a train line, numbered from `0` at the start to `N - 1` at the end. You can buy a ticket from station `i` to station `j` only when `i < j`, and its price is `price[i][j]`.

The train starts at station `0`. Each ticket moves you forward from where you are to a later station, and you may buy as many tickets as you like, one after another. Return the least total cost of travelling from station `0` to station `N - 1`.

Entries with `j <= i` are not tickets. They are filler and must be ignored. When `N` is 1, you are already at the last station, so the cost is 0.

## Constraints

- `1 <= N <= 400`, where `price` has `N` rows of `N` integers
- `0 <= price[i][j] <= 10000` for every `i < j`
- Entries with `j <= i` hold any integer from 0 to 10000
