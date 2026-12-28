## Try every cut on every piece

The first cut is hard to choose. What it earns depends on all the cuts that come after it.

So ask a smaller question: what is one piece worth at its best? There are only two choices. Sell it whole, at its price. Or cut it in two, and then each part is a piece of its own.

After a cut, the two parts have nothing more to do with each other. So the cut brings the best of one part plus the best of the other. Each part answers the same question in the same way. Try every cut and keep the largest total, or the piece's own price if that is larger.

The picture below runs this on the fourth example, a piece 2 tall and 2 wide. Watch the orange boxes, which are sizes we had already worked out.

<figure data-figure="every-cut"></figure>

It is correct, because every plan starts with some first cut or with no cut, and we try them all. But it repeats itself badly. Thirteen boxes hold only four different sizes. A piece 10 by 10 has 100 different sizes inside it and makes over 700 billion calls.

The number of calls can grow about five times with each unit of height or width, so the time is O(5^(m + n)). The calls waiting on each other take O(m + n) space, and the prices take O(m n).

## Best value for each size, from every straight cut

What a piece can earn depends only on its height and width. It doesn't matter which cuts made it. So work out each size once and write it down.

Let `best[h][w]` be the most money from a piece `h` tall and `w` wide. It starts as the price of that shape, or 0 if the shape has none. Then every cut may raise it.

Begin with wood 1 wide, where only the height matters. The picture below runs the second example. Each cut reads two values from the column and adds them. Watch what happens at 4 tall, which has no price of its own.

<figure data-figure="one-wide"></figure>

Cuts past the middle are skipped. Cutting 5 tall after 3 leaves parts 3 and 2 tall, the same two sizes as cutting after 2.

With both directions, the column becomes a grid. A piece can be cut across, which reads two cells above it in the same column. Or it can be cut down, which reads two cells to its left in the same row. The picture below fills the grid for the first example.

<figure data-figure="every-size"></figure>

Building each answer from smaller answers already kept is called dynamic programming.

### Why nothing is missed

Take the best plan for some piece. If it sells the piece whole, we counted that price. If not, it has a first cut, and we tried a cut leaving the same two sizes. The plan can't earn more from either part than that part's cell holds.

The order matters too. Both parts of a cut are shorter or narrower than the piece. Going row by row from the smallest height, and from the smallest width within a row, their cells are always finished first.

The trap is the grain. Suppose each price is also stored for the turned shape. Take wood 2 tall and 3 wide, where only a piece 1 tall and 2 wide has a price, 16. The 16 then also pays for a piece 2 tall and 1 wide. That gives 48, and the right answer is 32.

### Cost

There are `m × n` sizes. Each tries at most `m / 2` cuts across and `n / 2` cuts down, so the time is O(m n (m + n)). For wood 200 by 200 that is about 4 million additions. The grid takes O(m n) space.

A full board can earn 40 billion, which doesn't fit in a 32-bit integer. Keep the values in a 64-bit type.
