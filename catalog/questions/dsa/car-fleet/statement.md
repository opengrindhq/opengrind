A road runs from mile `0` to mile `target`. There are `n` cars on it, all driving toward `target` in the same direction. Car `i` starts at mile `position[i]` and drives at a steady `speed[i]` miles per hour.

A car cannot pass the car in front of it. When a faster car catches up with a slower car ahead, it slows to that car's speed and stays right behind it. A group of cars that drive together like this is called a fleet, and it moves at the speed of its slowest car. A car that catches a fleet exactly at `target` still counts as part of that fleet.

Return the number of fleets that reach `target`.

## Constraints

- `n == position.length == speed.length`
- `1 <= n <= 10^5`
- `0 < target <= 10^6`
- `0 <= position[i] < target`
- All values in `position` are unique.
- `0 < speed[i] <= 10^6`
