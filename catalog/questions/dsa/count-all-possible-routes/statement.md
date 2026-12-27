There are `n` cities on a straight road, and `locations[i]` is the position of city `i`. No two cities share a position, and they can be listed in any order.

You start in city `start` with `fuel` units of fuel. A move takes you from city `i` to any other city `j`. It costs `|locations[i] - locations[j]|` fuel, and you can't make a move that costs more than you have left.

A route is a sequence of moves from `start` that ends in `finish`.

- It may visit any city any number of times, including `start` and `finish`. It may pass through `finish` and carry on.
- It doesn't have to use all the fuel.
- If `start` and `finish` are the same city, the route with no moves counts.

Return the number of different routes from `start` to `finish`, modulo `10^9 + 7`.

<figure data-figure="question"></figure>

## Constraints

- `2 <= locations.length <= 100`
- `1 <= locations[i] <= 10^9`
- All values in `locations` are distinct.
- `0 <= start, finish < locations.length`
- `1 <= fuel <= 200`
