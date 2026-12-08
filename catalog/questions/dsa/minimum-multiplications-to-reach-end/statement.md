You start with the value `start`, and you have a list `arr` of `n` numbers. In one step, you pick any number from `arr`, multiply the current value by it, and keep only the remainder after dividing by 100000. That remainder is the new value. You can repeat the step as many times as you like.

Return the fewest steps needed to make the value equal to `end`. If `start` already equals `end`, the answer is 0. If `end` can never be reached, return -1.

Every value stays between 0 and 99999.

## Constraints

- `1 <= n <= 10^4`
- `1 <= arr[i] <= 10^4`
- `1 <= start, end <= 99999`
