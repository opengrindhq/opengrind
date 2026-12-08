A coin has a whole-number value, `coin`. You may exchange a coin for three smaller coins, worth floor(coin/2), floor(coin/3) and floor(coin/4). Each of those new coins may be exchanged the same way, and so on, as often as you like. You may also keep a coin as it is. Return the largest total value you can finish with.

The total can be far larger than the starting coin, so use a 64-bit integer.

## Constraints

- `0 <= coin <= 10^9`
