A change machine has to pay out exactly `amount` units. It can only use coins whose values appear in the list `coins`, and it holds an unlimited supply of every one of those values, so the same value may be paid out any number of times.

Return the minimum number of coins whose values add up to exactly `amount`. If no collection of coins adds up to exactly `amount`, return `-1`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= coins.length <= 12`
- `1 <= coins[i] <= 2^31 - 1`
- `0 <= amount <= 10^4`
