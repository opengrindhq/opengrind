You have `k` identical eggs and a tower of `n` floors, numbered from 1 to `n`. Somewhere in the tower is a hidden floor `f`, with `0 <= f <= n`. An egg dropped from a floor above `f` breaks. An egg dropped at or below `f` survives.

On each drop, pick an egg that is still intact and let it fall from a floor of your choice. A broken egg is lost. A surviving egg can be dropped again.

Return the fewest drops that always reveal `f`, however unlucky the outcomes are.

## Constraints

- `1 <= k <= 100`
- `1 <= n <= 10^4`
