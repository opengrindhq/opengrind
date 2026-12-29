You have to walk `distance` miles. Your battery starts with `battery` units of charge.

Each hour you do exactly one of these:

- **Charge.** The battery goes up by 1.
- **Walk one mile.** The battery drops. The first walk in a run of walks drops it by 0, the second by 1, the third by 2, and so on.

A run is a stretch of walks with no charge between them. A charge ends the run, so the next walk drops the battery by 0 again.

<figure data-figure="question"></figure>

You may walk only if the battery stays at 0 or more after the drop. You may always charge, and the battery has no upper limit.

Return the fewest hours needed to walk the whole distance.

## Constraints

- `1 <= distance <= 60`
- `0 <= battery <= 1000`
