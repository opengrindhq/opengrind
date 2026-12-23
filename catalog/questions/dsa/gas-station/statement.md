A circular road has `n` fuel stops, numbered `0` to `n - 1` in the direction of travel. After the last stop, the road leads back to stop `0`.

Stop `i` has `gas[i]` units of fuel. The leg from stop `i` to the next stop uses `cost[i]` units.

<figure data-figure="question"></figure>

A car starts at one of the stops with an empty tank. At every stop, including the first, it takes all the fuel there. The tank can hold any amount. The car can drive a leg only if it has at least the fuel that leg uses.

Return the index of a stop from which the car can drive once round the whole circle, back to where it began. If more than one stop works, return the smallest index. If none works, return `-1`.

## Constraints

- `n == gas.length == cost.length`
- `1 <= n <= 10^5`
- `0 <= gas[i], cost[i] <= 10^4`
