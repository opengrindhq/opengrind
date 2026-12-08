You have coins of several different values, listed in `coins`, and as many coins of each value as you like. Count how many different combinations of coins add up to exactly `amount`, and return that count.

A combination is described only by how many coins of each value it uses. The order the coins are picked in doesn't matter: `2 + 1 + 1` and `1 + 2 + 1` are the same combination.

If `amount` is `0`, return `1`: using no coins at all is one combination. If no combination adds up to `amount`, return `0`.

## Constraints

- `1 <= coins.length <= 300`
- `1 <= coins[i] <= 5000`
- `All values in coins are different.`
- `0 <= amount <= 5000`
- `The answer fits in a signed 32-bit integer.`
