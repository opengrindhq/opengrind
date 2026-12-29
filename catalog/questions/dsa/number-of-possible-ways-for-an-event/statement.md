An event has `n` performers and `x` stages. Each performer is put on one of the stages. All performers on the same stage form one band and perform together. A stage may be left empty.

The jury then gives each band a score from `1` to `y`. Two bands may get the same score, and an empty stage gets none.

<figure data-figure="question"></figure>

Return the number of different ways the event can go, modulo `10^9 + 7`. Two events are different when some performer is on a different stage, or some band gets a different score.

## Constraints

- `1 <= n <= 1000`
- `1 <= x <= 1000`
- `1 <= y <= 1000`
