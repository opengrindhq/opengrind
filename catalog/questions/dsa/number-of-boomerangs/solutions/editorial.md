## Check every triple

A boomerang has three points, and any of them could be the middle. We don't know which triples have matching distances.

The simplest way is to check them all. Pick a middle point `i`, then two other points, `j` and `k`. Measure from `i` to each. If the two distances match, add one to the count.

We compare squared distances, `dx × dx + dy × dy`. Two distances match exactly when their squares do. The squares are integers, so no rounding can spoil the match.

The picture below runs every triple of the first example. Watch the two green lines. They hold the same three points, with the outer two swapped.

<figure data-figure="every-triple"></figure>

It is correct, because no triple is skipped. But 500 points make about 124 million triples. That is O(n³) time and O(1) space, which is too slow. Most of the work is repeated: the same distance is measured again for every partner.

## Count equal distances from each middle point

Fix one middle point. An outer point matters only through its distance from the middle. So measure each point once, and keep a count for each squared distance. The points that share a distance form a group.

How many pairs does a group give? With `m` points in it, `j` can be any of the `m`. Then `k` can be any of the other `m − 1`. That is `m × (m − 1)` ordered pairs.

The picture below fixes the first point of a larger example as the middle. The grid has a cell for every ordered pair. Watch each new point settle its row and column: pairs inside its group are tinted, and the rest are crossed out.

<figure data-figure="one-middle"></figure>

One middle is not enough, since each point can have boomerangs of its own. So every point gets a turn, with fresh counts each time. The picture below adds up all six turns.

<figure data-figure="every-middle"></figure>

The counts live in a hash map, which finds the count for a distance in one step. The key is the squared distance, and the value is how many points have it.

### Why nothing is missed

Every boomerang has one middle, so it can only be found on that point's turn. On that turn its two outer points are in the same group. The formula counts each ordered pair of a group once.

The middle is in the list too, at distance 0 from itself. No other point is at distance 0, because all the points are different. So it is a group of one, and `1 × 0` adds nothing.

Two near misses give wrong answers:

- **Counting each pair once.** Using `m × (m − 1) / 2` ignores the order. On `points = [[0, 0], [1, 0], [-1, 0]]` it returns 1, but the answer is 2.
- **Adding the across and up steps.** That measures a walk along a grid, not a straight line. On `points = [[0, 0], [3, 0], [2, 1]]` it returns 2, but the answer is 0. From `(0, 0)`, both walks are 3 long, but the squared distances are 9 and 5.

### Cost

Each of the `n` middles measures all `n` points, then adds up at most `n` groups. That is O(n²) time: 250,000 measurements for 500 points. The hash map holds at most `n` counts and starts afresh for each middle, so it takes O(n) space.
