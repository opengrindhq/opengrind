## Check every pair

One distance is easy to work out. The hard part is finding the pairs at distance `k` without working out all of them.

Start with the simple way. Take each point with every later point. XOR the x values, XOR the y values, and add the two results. If the sum is `k`, count the pair.

The picture below does this on the fourth example, where `k` is 2. The grid has a cell for every pair: the row is the earlier point, the column the later one. Watch points 1 and 3. They are one step apart in x and one step apart in y. But 1 XOR 2 is 3, so their distance is 1 + 3 = 4.

<figure data-figure="every-pair"></figure>

No pair is skipped, so the count is right. But 50,000 points make about 1.25 billion pairs. That is O(n²) time and O(1) space, which is too slow.

## Count earlier points on each matching spot

Take one point and ask where a partner could be. The distance has two parts, one from x and one from y, and they add up to `k`. So if the x part is `a`, the y part must be `k - a`.

Now fix one such split. The picture below shows what it leaves for the first point, (1, 3), when `k` splits as 1 + 1. In each row of XOR results, a number appears only once. So only one x fits, and only one y.

<figure data-figure="one-spot"></figure>

This holds for numbers of any size, because XOR undoes itself. If `x XOR partner = a`, then `partner = x XOR a`. So each split of `k` leaves one exact spot: `(x XOR a, y XOR (k - a))`.

That gives a faster way. Keep a count of the earlier points on each spot. For each new point:

1. Go through every split of `k`, from `0 + k` to `k + 0`.
2. For each split, work out the spot and add the number of earlier points on it.
3. After all the splits, add the point itself to the counts.

The picture below runs this on the same points. Our point is blue. The spot it asks about is orange when empty and green when earlier points are there. Watch the last point, (0, 2): one lookup finds both points on (1, 3).

<figure data-figure="ask-spots"></figure>

The counts live in a hash map, a table that finds a value by its key in constant time on average. The key is the spot. Every value here fits in 20 bits, even after the XOR, so the code packs x and y into one number.

### Why each pair counts once

Every pair has an earlier point and a later one. When the later one asks, the earlier one is already counted. The earlier one asked too soon to see the later one. And two points have only one x part, so only one split finds their pair.

The order matters when `k` is 0. Then the only split is `0 + 0`, and the spot is the point's own. If a point joined the counts before asking, it would find itself. On `[[1, 2], [3, 4]]` with `k = 0`, that mistake returns 2, but the answer is 0.

### Cost

Each of the `n` points makes `k + 1` lookups, so this is O(n · k) time. With 50,000 points and `k = 100`, that is about 5 million lookups. The hash map holds at most one entry per point, so it takes O(n) space.
