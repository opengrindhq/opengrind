A car drives along a straight road from mile `0` to mile `target`, always forward.

Fuel stations stand along the road, listed in the order the car meets them. Station `i` is at mile `stations[i][0]` and holds `stations[i][1]` liters of fuel.

The car starts with `start_fuel` liters and uses one liter for each mile. Its tank has no size limit. At a station it may drive by, or stop and take all the fuel there.

<figure data-figure="question"></figure>

Return the fewest stops that get the car to `target`, or `-1` if it can't get there.

A car that arrives with exactly `0` liters left has still arrived. That holds at a station, where it can then refuel, and at the target.

## Constraints

- `1 <= target, start_fuel <= 10^9`
- `0 <= stations.length <= 500`
- `1 <= stations[i][0] < target`, and the positions are strictly increasing.
- `1 <= stations[i][1] < 10^9`
