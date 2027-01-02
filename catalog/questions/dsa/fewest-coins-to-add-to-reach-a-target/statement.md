You have a list of coins, in any order. Each coin is worth a whole number of at least 1, and several coins may be worth the same.

An amount is **makeable** when one or more of the coins add up to exactly that amount. Each coin can be used at most once in a sum. Two coins of the same worth are two separate coins.

You may add new coins to the list. Each new coin can be worth any whole number of at least 1.

<figure data-figure="question"></figure>

Return the fewest new coins you need so that every whole number from 1 up to `target` is makeable. If nothing needs adding, return 0.

## Constraints

- `1 <= target <= 10^5`
- `1 <= coins.length <= 10^5`
- `1 <= coins[i] <= target`
