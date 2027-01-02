## Try every walk

The city that spells one block best may have no road to the city that spells the next. So we can't pick the best next city each time. On the last example, that starts at city 0 and ends with 5 mismatches. Starting at city 1, one letter worse, gives 2.

The safe way is to try every walk. Start at each city. Go on to each neighbour in turn, one block at a time, adding up the letters that come out wrong. When a walk has all its cities, compare its total with the best so far.

The picture below does this on the last example, one walk a step. Watch the fifth walk: at the middle block it stands on the same city as the first one.

<figure data-figure="every-walk"></figure>

No walk is skipped, so the answer is right. But each block multiplies the number of walks by the number of neighbours. With 50 cities all joined to each other and 500 blocks, that never finishes. The time is O(n × d^(K−1) + M), where d is the most roads at one city and M is the number of roads. The space is O(n + M + K), for the lists of neighbours and the walk being tried.

## Keep one count for each city and block

The first and fifth walks stood on the same city at the same block, with 3 and 6 mismatches. From there on, both have the same roads and the same letters to match. So whatever the fifth walk does next, the first can do too, and stay 3 ahead.

That holds for any city and block. Of all the walks standing there, only the one with the fewest mismatches so far can matter. One number for each city and block is enough, and there are only `n × K` of those.

So fill a row of counts for each block, starting with the first. A city's count in the first row is the letters its code gets wrong. In each later row, take the smallest count among its neighbours in the row above, then add the city's own wrong letters.

The picture below fills the rows on the same example. The blue boxes are the ones each new box reads.

<figure data-figure="one-box-per-city"></figure>

Solving each smaller question once and building on the saved answers is called dynamic programming. The code keeps only two rows, because a row reads nothing older than the one above it.

### Why nothing is missed

Every walk to a city comes through one of its neighbours, and the row above already holds the best walk to each neighbour. So each new box is the best walk to its city. The whole walk may end anywhere, so the answer is the smallest box in the last row.

### The trap: a count you can't walk from

It is tempting to add to the smallest count in the whole row above. That count may belong to a city with no road to this one. On `disconnected-pair`, city 2 spells the first block perfectly and city 3 spells the second. Jumping between them would give 0, but no road joins them. The answer is 6.

A city that no walk can step into gets ∞, never 0, so nothing is built on it. In the picture, city 3 spells the last block exactly and still can't be used.

### Cost

Each block looks at every city once and at every road twice, once from each end. That is O(K × (n + M)) time: for the largest input, about 500 × 2,500 = 1.25 million small steps. The lists of neighbours and the two rows take O(n + M) space.
