There are `n` dishes, numbered `0` to `n - 1`, and a list of orders you may buy. Order `i` is `orders[i] = [L, R, C]`: it costs `C` and serves every dish from `L` to `R`, both ends included.

<figure data-figure="question"></figure>

Choose a set of orders so that every dish is served by at least one of them. Orders may overlap, and each can be bought at most once.

Return the smallest total cost of such a set.

The orders come in no fixed sequence, and the same range may appear more than once. Every dish is served by at least one order in the list, so an answer always exists.

## Constraints

- `1 <= n <= 10^5`
- `1 <= orders.length <= 10^5`
- `0 <= L <= R <= n - 1` for every order
- `0 <= C <= 10^4`
