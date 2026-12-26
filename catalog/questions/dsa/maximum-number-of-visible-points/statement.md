A watcher stands at a fixed `location` on a grid. They can turn to face any direction, but they can't leave that spot.

The watcher sees through a wedge that is `angle` degrees wide, half of it on each side of the direction they face. A point exactly on an edge of the wedge is seen.

Points never block one another, and several points may share the same coordinates. A point at the watcher's own spot is always seen, whichever way the watcher faces.

Given `points`, `angle` and `location`, return the greatest number of points the watcher can see at once.

<figure data-figure="question"></figure>

## Constraints

- `1 <= points.length <= 10^5`
- `points[i]` and `location` are `[x, y]` pairs of integers
- `0 <= angle < 360`
- `0 <= x, y <= 100` for every coordinate
