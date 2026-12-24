A hiker walks a trail of `n` steps, starting at point 0, at altitude 0. The array `gain` says how the altitude changes on each step: `gain[i]` is the change from point `i` to point `i + 1`. A positive gain climbs, a negative one descends, and zero stays level.

<figure data-figure="question"></figure>

Return the altitude of the highest point on the trail. The starting point counts, and altitudes can go below 0.

## Constraints

- `1 <= gain.length <= 100`
- `-100 <= gain[i] <= 100`
