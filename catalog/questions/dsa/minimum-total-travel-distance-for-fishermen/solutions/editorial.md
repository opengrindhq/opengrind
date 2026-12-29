## Simulate every gate order

Once the order of the gates is fixed, nobody has a choice left. Each fisherman walks to the nearest free spot. The hard part is that an early group can take the spots a later group needed, and we can't see the damage until everyone has settled.

So start with one order and work out its total.

### Placing one group

The slow way is to check every spot for every fisherman. With 100,000 of each, that is 10 billion checks for one order.

Keep a list of the free spots, in order, instead. The nearest free spot to a gate is then one of two: the first one below the gate, or the first one from the gate up. Every other free spot is farther on the same side. Call these two positions `lo` and `hi`.

Each fisherman takes the nearer of the two, and that marker moves one step outward. So a group always fills one unbroken stretch of the free list. When it has settled, we cut the stretch out, and the next group never sees those spots. Two markers moving through a list like this is called two pointers.

The picture below opens the gates of the last example as listed: A, B, C. Watch the free list close up each time a new gate opens.

<figure data-figure="one-order"></figure>

The total is 7, and the last fisherman walks 3 of it. Gate C had one person waiting at spot 2, but the groups before had taken everything from 1 to 4.

### Choosing the order

Three gates can open in only 3 × 2 × 1 = 6 orders. So we don't need a clever rule for the best one: play all six and keep the smallest total.

<figure data-figure="every-order"></figure>

The best total is 3, and both orders that reach it open B first. B is the middle gate, and its group settles before the others hem it in.

### Why nothing is missed

An order decides every step, so each order has exactly one total. We work out all of them, and the answer is the smallest.

A single fixed rule isn't safe. Opening the biggest group first fails on `n = 5`, `gates = [3, 2, 5]`, `fishermen = [2, 1, 1]`. The two at gate 3 take spots 3 and 2, so the one at gate 2 has to walk. That gives 2, but opening gate 2 first gives 1.

Ties matter too. Going up instead of down costs that fisherman the same, but it leaves different spots for the next group.

### Cost

For each order we build a list of `n` spots, and each of at most `n` fishermen moves one marker one step. Cutting out a stretch shifts the list once per gate. That is O(n) work, done six times, so the time is O(n). The free list and the taken spots use O(n) space.

One group of 99,999 at spot 1 already walks almost 5 billion in all, so keep the total in a 64-bit integer.
