You are given `asteroids`, a list of nonzero integers: a row of asteroids in space, from left to right.

- The absolute value is the asteroid's size.
- The sign is its direction: a positive one moves right, a negative one moves left. All move at the same speed.

Two asteroids collide when the left one moves right, the right one moves left, and no asteroid is left between them. The smaller one is destroyed, and the bigger one carries on unchanged. If they are the same size, both are destroyed. Asteroids that move the same way never collide.

You are also given `lefts` and `rights`, two lists of the same length. Query `k` asks about the asteroids from position `lefts[k]` to position `rights[k]`, both included. Positions start at 0. For that query, pretend no other asteroids exist, and let these collide until nothing more can. Every query starts again from the original row.

<figure data-figure="question"></figure>

Return a list whose `k`-th value is the number of asteroids left in query `k`.

## Constraints

- `1 <= asteroids.length <= 1000`
- `-1000 <= asteroids[i] <= 1000`, and `asteroids[i]` is never 0
- `1 <= lefts.length == rights.length <= 1000`
- `0 <= lefts[k] <= rights[k] < asteroids.length`
