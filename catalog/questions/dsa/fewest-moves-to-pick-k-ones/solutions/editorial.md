## Price every one from every cell

Alice can slide ones in from both sides, create new ones, and stand anywhere. Trying every order of moves is hopeless. But once she picks a cell, each one has a fixed price.

- **A one already in the row** costs its distance to her. Each slide brings it one cell closer.
- **A created one** costs 2 moves: one to create it in the cell beside her, one to slide it in.

What if both cells beside her hold ones? Those two cost 1 each, so she takes them first. That leaves an empty cell to create in.

So for each cell, list the prices, sort them, and add up the `k` lowest. The picture below does this on the fourth example. Watch how the price list changes as Alice moves.

<figure data-figure="price-list"></figure>

The list always offers `min(k, max_changes)` created ones at 2 each. The fewest moves are 5, with Alice on cell 2 or cell 3.

This is correct, but it prices the whole row again for every cell. With `n` cells, that takes O(n × (n + k) log(n + k)) time and O(n + k) space. For 100,000 cells it is far too slow.

## Slide the near ones in, create the rest

The price of a created one never changes, and that removes the sorting. A one within 2 cells costs no more than a created one, so slide it in. A one farther away costs more, so create instead.

Only the limit gets in the way. If `max_changes` is too small to cover the rest, more ones must slide in, nearest first. The picture below runs this on the same row. Watch the two end cells, where the limit forces a far one in.

<figure data-figure="near-first"></figure>

Counting the near ones is quick. Keep the indices of the ones in a list, `ones`. It is in increasing order, so a binary search finds where the range from `a - 2` to `a + 2` starts and ends.

### Adding the distances

Now we know how many ones slide in, but adding their distances one at a time is still slow. The ones taken sit next to each other in `ones`, some on Alice's left and the rest on her right.

A one at index `p` on her left is `a - p` away. So the left side costs `left × a` minus the sum of those indices. The right side is the same the other way round. Prefix sums, the running totals of `ones`, give either index sum with one subtraction.

<figure data-figure="two-sides"></figure>

How many come from each side? A second binary search finds out. Suppose we take `mid` from the left and the rest from the right. If the next one on the left is nearer than the farthest one taken on the right, swapping them saves moves, so `mid` is too small. Otherwise `mid` is enough.

### Why the code asks for a zero cell

The code works out the price of a created one, as `1 + dz` or `1 + dn`. Here `dz` is the distance to the nearest zero cell, and `dn` to the nearest other one. Every cell has a neighbour, so the nearer of the two is always 1 away, and the price is 2.

When only ones are beside Alice, she must take one of them before creating there. That is the `thr` in the code: at least 2 taken if her own cell holds a one, otherwise at least 1.

### Why nothing is missed

With Alice's cell fixed, no order of moves beats these prices. A slide moves one one by one cell, and a created one needs at least two moves. So the cheapest `k` prices are the best for that cell, and we try every cell.

The usual slip is to charge a created one a single move. On `nums = [0, 0, 1, 0, 0]` with `k = 2` and `max_changes = 1`, that gives 1, but the answer is 2.

### Cost

Each cell does a few binary searches, so the time is O(n log n). The index lists and the prefix sums take O(n) space.
