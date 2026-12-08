A circular road has `n` fuel stops, numbered from `0` to `n - 1` in the direction of travel. Stop `i` has `gas[i]` units of fuel for sale. Driving from stop `i` to the next stop, which comes after the last stop back at stop `0`, uses `cost[i]` units.

A car starts at one stop with an empty tank. The tank holds any amount. At each stop the car may take all of that stop's fuel, and it must have enough fuel to reach the next stop without running dry on the way.

Find the stop to start from so the car can drive once all the way round the circle, and return its index. If more than one stop works, return the smallest such index. If no stop works, return `-1`.

## Constraints

- `n == gas.length == cost.length`
- `1 <= n <= 10^5`
- `0 <= gas[i], cost[i] <= 10^4`
