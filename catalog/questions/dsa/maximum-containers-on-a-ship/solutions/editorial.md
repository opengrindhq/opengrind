## Load one at a time

Two things can stop the loading: the deck fills up, or the ship reaches its weight limit. We don't know in advance which one comes first.

So start with the most direct way: load the ship. Every container weighs the same, so it doesn't matter which one goes on next. Add its weight to the total. If the new total is over `max_weight`, leave that container off and stop. Otherwise load it and carry on until every cell is full.

The picture below loads the first example, where `n = 3`, `w = 4` and `max_weight = 30`. Watch the column on the right grow toward the top of the shaded band.

<figure data-figure="one-by-one"></figure>

The eighth container would bring the total to 32, so it stays off. Two cells are still empty, but the answer is 7.

A total equal to the limit is allowed. So the check is `total > max_weight`, not `total >= max_weight`. The test `exact-weight` has 7 containers that weigh exactly 49, the limit. With `>=`, the code returns 6.

This is correct, but it takes one step for each container. A deck of 1,000 by 1,000 cells can take a million steps. That is O(n²) time. It keeps only a few numbers, so it uses O(1) space.

## Take the smaller limit

The steps above never make a choice. They only count, and each of the two counts can be worked out with one sum.

- **The deck:** `n` rows of `n` cells hold `n × n` containers.
- **The weight:** `max_weight ÷ w`, rounded down, is how many containers the ship can carry. Round down, because part of a container can't be loaded.

The picture below works out both counts for the first example and lines them up. Watch which row of boxes ends first.

<figure data-figure="two-limits"></figure>

In the second example the other row ends first. The deck has 4 cells, while the weight would allow 10 containers.

<figure data-figure="full-deck"></figure>

So the answer is `min(n * n, max_weight // w)`.

### Why it's correct

More containers than either count would break that limit, so the answer can't be larger than the lower count. A load of exactly the lower count fits the deck and the weight. So the answer can't be smaller either.

When one container is already too heavy, the division gives 0. The third example shows this: 6 ÷ 7 rounds down to 0. No special case is needed.

### Near misses

- **Leaving out the deck.** On `heavy-cap-small-deck` the weight allows a billion containers, but the deck has 9 cells.
- **Rounding up.** On the first example, 30 ÷ 4 is 7.5. Rounding up gives 8 containers, which weigh 32.
- **Using `n` for the number of cells.** On the first example that returns 3. The deck has 3 rows of 3 cells, so it holds 9.

### Cost

There is one multiplication, one division and one comparison, whatever the size of the deck. That is O(1) time and O(1) space.
