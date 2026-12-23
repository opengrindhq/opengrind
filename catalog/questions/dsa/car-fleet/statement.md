A one-lane road runs from mile `0` to mile `target`. Every car on it drives toward `target`. Car `i` starts at mile `position[i]` and drives at `speed[i]` miles per hour.

A car can never pass another. When it catches a slower car in front, it slows to that car's speed and stays right behind it.

Cars that drive together like this form a **fleet**. A car on its own is a fleet too. A car that catches a fleet exactly at `target` still counts as part of it.

<figure data-figure="question"></figure>

Return the number of fleets that reach `target`.

## Constraints

- `n == position.length == speed.length`
- `1 <= n <= 10^5`
- `0 < target <= 10^6`
- `0 <= position[i] < target`
- No two cars start at the same mile. The cars are given in any order.
- `0 < speed[i] <= 10^6`
