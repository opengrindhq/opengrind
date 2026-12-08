An event has `n` performers and `x` stages. Each performer, as they arrive, is put on one of the `x` stages. All performers on the same stage form one band and perform together. Some stages may have no performers at all.

When the performances end, the jury gives each band a score from `1` to `y`, inclusive. Each band gets its own score.

Return the number of different ways the event can go. Two events are different when some performer is on a different stage, or some band gets a different score. Because the count can grow huge, report it modulo `10^9 + 7`.

## Constraints

- `1 <= n <= 1000`
- `1 <= x <= 1000`
- `1 <= y <= 1000`
