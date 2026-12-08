## Simulate second by second

Each second, look at every standing domino. If exactly one of its neighbours is falling toward it, it falls the same way next second. If both neighbours push toward it, or neither does, it stays standing. Repeat until a second passes with no change, then return the state.

This is correct, because it applies the rules directly. But a single chain can take about n/2 seconds to settle, and each second costs n steps, so the total is O(n²) time. Fine for a short line, far too slow for 100,000 dominoes.

## Fill each stretch between two pushes

Look at the line as a series of pushes with stretches of standing dominoes between them. Only the two pushes at the ends of a stretch can change it, so each stretch can be handled on its own.

Add an `L` in front of the line and an `R` after it, so the first and last stretches have a push at each end. Walk from one pushed domino to the next, with `last` as the previous pushed position and `i` as the current one. Let `gap` be the number of standing dominoes between them.

- Same direction at both ends: fill the whole stretch with that direction.
- `R` at `last` and `L` at `i`: the two waves meet. Fill the first `gap // 2` dominoes with `R` and the last `gap // 2` with `L`. If `gap` is odd, the middle domino stays standing.
- `L` at `last` and `R` at `i`: the stretch is pushed apart, so it stays standing.

On the first example, `..R...L.` with sentinels, the stretch between the `R` at position 2 and the `L` at position 6 has `gap = 3`. Half of that is 1, so position 3 falls right and position 5 falls left. Position 4 stays standing. The stretch before position 2 and the one after position 6 are both pushed apart or at an edge, so they stay as they are. The answer is `..RR.LL.`.

The walk visits each domino once and fills each one at most once, so the work is O(n) time, with O(n) for the output.
