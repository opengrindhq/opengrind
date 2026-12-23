A car drives east along a straight road. It starts empty at kilometre 0 and never turns back. It has `capacity` seats for passengers.

Each trip in `trips` is `[passengers, from, to]`. That many people get on at kilometre `from` and get off at kilometre `to`. The trips can come in any order, and some may be the same.

People who get off at a kilometre leave before anyone gets on there, so their seats are free again.

<figure data-figure="question"></figure>

Return `true` if the car can carry every trip and never hold more people than it has seats. Otherwise return `false`.

## Constraints

- `1 <= trips.length <= 1000`
- `trips[i].length == 3`
- `1 <= trips[i][0] <= 100`
- `0 <= trips[i][1] < trips[i][2] <= 1000`
- `1 <= capacity <= 10^5`
- All values are integers.
