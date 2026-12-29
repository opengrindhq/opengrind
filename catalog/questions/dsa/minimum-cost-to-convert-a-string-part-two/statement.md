You have two strings `source` and `target` of the same length, and a list of rules. Rule `i` replaces the text `original[i]` with the text `changed[i]`, which has the same length, for a price of `cost[i]`. The same pair of texts may be listed more than once.

You start with `source`. One operation picks a stretch of the current string that reads exactly `original[i]`, writes `changed[i]` over it, and pays `cost[i]`. You may do any number of operations, one after another, and use a rule as often as you like.

Any two operations must cover either exactly the same positions or no position in common. Stretches that partly overlap are not allowed.

<figure data-figure="question"></figure>

Return the least total cost that turns `source` into `target`, or `-1` if it cannot be done.

## Constraints

- `1 <= source.length == target.length <= 1000`
- `source` and `target` contain only lowercase English letters
- `1 <= cost.length == original.length == changed.length <= 100`
- `1 <= original[i].length == changed[i].length <= source.length`
- `original[i]` and `changed[i]` contain only lowercase English letters
- `original[i] != changed[i]`
- `1 <= cost[i] <= 10^6`
