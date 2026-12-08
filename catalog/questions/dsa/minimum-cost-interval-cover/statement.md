There are `n` dishes, numbered 0 to n-1. You may buy from a list of orders. Order `i` is `orders[i] = [L, R, C]`: it costs `C` and serves every dish from `L` to `R`, inclusive. Each order can be bought at most once.

Choose a set of orders so that every dish is served by at least one chosen order. Return the smallest total cost of such a set. Orders may overlap. Every dish is served by at least one order, so a valid set always exists.

## Constraints

- `1 <= n <= 10^5`
- `1 <= orders.length <= 10^5`
- `0 <= L <= R <= n - 1` for every order
- `0 <= C <= 10^4`
