You have some coins. Coin `i` is worth `coins[i]`. The coins come in any order, and two coins can have the same value.

Pick any of the coins, each at most once, and add up their values. An amount is **makeable** when some choice of coins adds up to it. Picking no coins makes 0, so 0 is always makeable.

Find the largest `m` such that every whole number from 0 to `m - 1` is makeable. Return `m`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= coins.length <= 4 * 10^4`
- `1 <= coins[i] <= 4 * 10^4`
