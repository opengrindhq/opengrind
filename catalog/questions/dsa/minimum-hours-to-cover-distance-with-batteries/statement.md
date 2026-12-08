You need to cover `distance` miles, one mile per hour of walking. You start with `battery` units of charge.

Each hour you do exactly one of these:

- Charge: the battery goes up by 1.
- Walk one mile. The battery drops by an amount that depends on the walks just before it. A walk that is the first hour, or follows a charge, drops the battery by 0. Each further walk in the same run of walks drops it by one more than the walk before: 0, then 1, then 2, and so on. A charge ends the run.

A walk is allowed only if the battery stays at 0 or more after its drop. A charge is always allowed.

Return the fewest hours needed to cover the whole distance.

## Constraints

- `1 <= distance <= 60`
- `0 <= battery <= 1000`
