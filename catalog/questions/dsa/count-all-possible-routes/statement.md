You have `locations.length` cities. City `i` sits at position `locations[i]` on a straight road. The positions are distinct.

You begin in city `start` with `fuel` units of fuel. One move takes you from your current city to any other city `j`. It costs `|locations[i] - locations[j]|` fuel, where `i` is the city you are leaving. You cannot make a move that costs more fuel than you have left.

A route is a sequence of moves that begins at `start` and ends at `finish`. A route may visit any city any number of times, including `start` and `finish`. It may pass through `finish` and carry on before it ends. A route with no moves counts when `start` and `finish` are the same city. A route is valid when the total cost of its moves is at most `fuel`.

Return how many valid routes go from `start` to `finish`, modulo `10^9 + 7`.

## Constraints

- `2 <= locations.length <= 100`
- `1 <= locations[i] <= 10^9`
- All values in `locations` are distinct.
- `0 <= start, finish < locations.length`
- `1 <= fuel <= 200`
