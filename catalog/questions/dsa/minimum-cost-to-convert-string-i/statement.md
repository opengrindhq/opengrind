You have two strings, `source` and `target`, of the same length. Both use lowercase letters.

You also have a list of allowed letter changes. Change `i` lets you turn the letter `original[i]` into the letter `changed[i]`, for a price of `cost[i]`. A change only works in the direction it is written. Several changes may name the same pair of letters; you may use any of them. Changes can be chained: you can turn one letter into a second, then the second into a third, paying for each step.

In one operation you pick one position of the string and change its letter using a single allowed change, paying that change's price. You can do any number of operations, in any order.

Return the least total cost to turn `source` into `target`. If some position can never be changed into the letter it needs, return `-1`.

## Constraints

- `1 <= source.length == target.length <= 10^5`
- `1 <= original.length == changed.length == cost.length <= 2000`
- `source`, `target`, `original` and `changed` use only lowercase English letters.
- `1 <= cost[i] <= 10^6`
