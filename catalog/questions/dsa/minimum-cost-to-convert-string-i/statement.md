You have two strings, `source` and `target`, of the same length.

You also have a list of allowed letter changes. Change `i` turns the letter `original[i]` into the letter `changed[i]` and costs `cost[i]`. It works in that direction only. The same pair of letters may be listed more than once, with different costs, and you may use any of them.

<figure data-figure="question"></figure>

In one operation you pick one position of `source` and apply one allowed change to the letter there. You can do any number of operations, so a letter may go through other letters on its way. You pay for every change.

Return the least total cost to turn `source` into `target`. If that can't be done, return `-1`.

## Constraints

- `1 <= source.length == target.length <= 10^5`
- `1 <= original.length == changed.length == cost.length <= 2000`
- `source`, `target`, `original` and `changed` use only lowercase English letters.
- `original[i]` and `changed[i]` may be the same letter.
- `1 <= cost[i] <= 10^6`
