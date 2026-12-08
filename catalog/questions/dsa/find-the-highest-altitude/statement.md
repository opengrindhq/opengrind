A hiker sets out from sea level and walks a trail made of `n` steps. Point 0 is the starting spot, at altitude 0. The array `gain` says how much the altitude changes on each step: `gain[i]` is the change between point `i` and point `i + 1`. A positive gain climbs, and a negative gain descends.

Return the highest altitude reached at any point on the trail, counting the starting point.

## Constraints

- `1 <= gain.length <= 100`
- `-100 <= gain[i] <= 100`
