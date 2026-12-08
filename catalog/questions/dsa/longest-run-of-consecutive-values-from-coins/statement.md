You own a set of coins. Coin `i` is worth `coins[i]`. You may pick any subset of the coins, including the empty subset, and add up their values. A whole number is makeable when some subset adds up to it.

Find the largest count `m` such that every whole number from 0 up to `m - 1` is makeable, and return `m`.

Zero is always makeable, from the empty subset. Two coins can share a value.

## Constraints

- `1 <= coins.length <= 4 * 10^4`
- `1 <= coins[i] <= 4 * 10^4`
