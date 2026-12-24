You have coins of different values, listed in `coins`, and as many of each value as you like. Return how many combinations of coins add up to exactly `amount`.

A combination is set by how many coins of each value it uses. The order you pick them in doesn't matter: `2 + 1 + 1` and `1 + 2 + 1` are the same combination.

- If `amount` is `0`, return `1`: using no coins is one combination.
- If no combination adds up to `amount`, return `0`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= coins.length <= 300`
- `1 <= coins[i] <= 5000`
- All values in `coins` are different. They can come in any order.
- `0 <= amount <= 5000`
- The answer fits in a signed 32-bit integer.
