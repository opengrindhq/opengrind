You start with the value `start`, and you have a list `arr` of `n` numbers. In one step, you pick any number from `arr`, multiply the current value by it, and keep only the remainder after dividing by 100000. That remainder is the new value, so it is always from 0 to 99999.

You can take as many steps as you like and pick the same number again. `arr` may hold the same number more than once.

Return the fewest steps needed to make the value equal to `end`. If `start` already equals `end`, the answer is 0. If `end` can never be reached, return -1.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^4`
- `1 <= arr[i] <= 10^4`
- `1 <= start, end <= 99999`
