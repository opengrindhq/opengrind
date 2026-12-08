You are given two lists of equal length: `instructions` holds only the words "add" or "jump", and `values` holds integers. A pointer begins at position 0 with a total of 0.

Each round, check where the pointer sits. If it has moved off the lists, or onto a position it has already processed, the process ends. Otherwise, mark that position as processed. For "add", increase the total by `values[i]` and move the pointer forward by one. For "jump", move the pointer by `values[i]` and leave the total unchanged.

Return the total once the process ends.

## Constraints

- `1 <= instructions.length <= 10^5`
- `instructions.length == values.length`
- Each entry of `instructions` is "add" or "jump"
- `-1000 <= values[i] <= 1000`