You have two identical eggs and a building with `n` floors, numbered from 1 up to `n`. Somewhere in the building is a hidden floor `f`, where 0 <= f <= n. An egg dropped from a floor above `f` breaks. An egg dropped from floor `f`, or from any floor below it, survives.

On each move you take an egg that is still whole and drop it from a floor of your choice. A broken egg is gone for good. An egg that survives can be dropped again.

Return the fewest moves that always settle the value of `f`, whatever the eggs do.

## Constraints

- `1 <= n <= 1000`
