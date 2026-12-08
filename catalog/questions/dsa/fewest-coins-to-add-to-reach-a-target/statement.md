You have a list of coins. Each coin is worth a whole number of at least 1. A value is makeable when some group of one or more coins from the list adds up to exactly that value. Each coin can be used at most once in a group.

You are given `target`. You may add new coins to the list, and each new coin can be worth any whole number you like. Return the fewest new coins you need so that every whole number from 1 up to `target` is makeable.

## Constraints

- `1 <= target <= 10^5`
- `1 <= coins.length <= 10^5`
- `1 <= coins[i] <= target`
