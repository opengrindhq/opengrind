A car drives east along a straight road. It starts at kilometre 0 and can only move forward. It has `capacity` seats, and the number of people in it must never be more than that.

Each trip is `[passengers, from, to]`. That many people get on at kilometre `from` and get off at kilometre `to`, where `from < to`. Trips are listed in no particular order.

If someone gets off at a kilometre, their seats are free before anyone gets on at that same kilometre.

Return `true` if the car can carry every trip from pickup to drop-off without ever holding more people than it has seats. Otherwise return `false`.

## Constraints

- `1 <= trips.length <= 1000`
- `trips[i].length == 3`
- `1 <= trips[i][0] <= 100`
- `0 <= trips[i][1] < trips[i][2] <= 1000`
- `1 <= capacity <= 10^5`
