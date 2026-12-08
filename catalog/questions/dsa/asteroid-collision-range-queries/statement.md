You are given `asteroids`, a list of nonzero integers. Asteroid `i` has size `abs(asteroids[i])`. A positive value moves right and a negative value moves left, all at the same speed. Two asteroids collide only when a right-moving one is directly followed by a left-moving one. In a collision the smaller asteroid breaks apart and is removed. If both have the same size, both are removed. Asteroids moving the same way never collide. When an asteroid is removed, the asteroids on either side of it become directly next to each other, so they can collide later.

You are also given `lefts` and `rights`, two lists of the same length. Each pair `lefts[k]` and `rights[k]` is one query. For a query, pretend that only the asteroids from position `lefts[k]` to position `rights[k]`, inclusive, exist. Let them collide as described and count how many are still alive. Positions start at 0. Queries are independent of each other.

Return a list whose k-th value is the survivor count for the k-th query.

## Constraints

- `1 <= asteroids.length <= 1000`
- `-1000 <= asteroids[i] <= 1000`, and `asteroids[i]` is never 0
- `1 <= lefts.length == rights.length <= 1000`
- `0 <= lefts[k] <= rights[k] < asteroids.length`
