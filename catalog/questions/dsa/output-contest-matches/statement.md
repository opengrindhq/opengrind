Teams are numbered 1 to `n`, and a lower number means a stronger team. `n` is a power of 2, so the contest is a knockout: teams play in rounds until one champion is left.

In each round, the units still in the contest are matched up. A unit is a single team at first. Take the strongest unit left and match it with the weakest, then the next strongest with the next weakest, and so on until every unit has a match. A unit's strength is the strength of its strongest team. After a match, the two sides move on to the next round together as one unit, keeping the whole bracket inside it.

Return the final bracket as a string. A single team is written as its number. A match between two units is written as `(a,b)`, where `a` is the unit holding the stronger team and `b` is the other unit. The string has no spaces.

## Constraints

- `n` is a power of 2.
- `2 <= n <= 65536`
