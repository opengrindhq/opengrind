A car has to drive east along a straight road from mile `0` to mile `target`. It never drives west.

Fuel stations stand along the road. Station `i` is `stations[i][0]` miles from the start, and it holds `stations[i][1]` liters of fuel. The stations are listed in order of position.

The car starts with `start_fuel` liters. Its tank has no size limit, and it uses one liter for every mile it drives. When the car reaches a station, it may stop and take all of that station's fuel.

Return the fewest stops the car must make to reach `target`. If it cannot reach `target`, return `-1`.

A car that reaches a station, or the destination, with no fuel left has still arrived, so it may refuel there.

## Constraints

- `1 <= target, start_fuel <= 10^9`
- `0 <= stations.length <= 500`
- `1 <= stations[i][0] < target`, and the positions are strictly increasing.
- `1 <= stations[i][1] < 10^9`
