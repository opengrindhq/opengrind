## Try every order

The set of cuts is fixed, but the bill is not. A cut costs the length of the piece it lands in, and that length depends on which cuts came before it.

The simplest way is to try every order. Keep a list of the pieces. For each cut, find the piece it lands in, add that piece's length, and split it. Keep the cheapest total.

The picture below does this for the second example, a stick of 10 with cuts at 3, 1 and 7. Each row is one cut, and the coloured boxes are the piece it pays for. When the first cut lands near an end, the second row is still long.

<figure data-figure="every-order"></figure>

It is correct, because no order is skipped. But `c` cuts have `c!` orders, and each takes up to O(c²) steps to follow. That is O(c! × c²) time and O(c) space. Ten cuts already have over 3 million orders, and we can be given 100.

## Fill a table over pairs of marks

The first two orders in that picture cost the same. Both cut at 3 first, and then the cuts at 1 and 7 sit in different pieces. Neither can change what the other costs.

That is true of any first cut. It costs the length of the piece, and it leaves two pieces that no longer affect each other. The picture below shows it on the same stick.

<figure data-figure="first-cut"></figure>

So take any piece. Suppose we know the least cost for every piece with fewer cuts inside. Try each cut in the piece as the first one, and add three numbers: the length of the piece, the least cost of its left side, and the least cost of its right side. The smallest sum is the least cost for the piece.

Which pieces can there be? Sort the cuts and add the two ends, `0` and `n`. Call these places marks. Every piece runs from one mark to another, so a table with a cell for each pair of marks holds them all.

A piece between two marks side by side has no cut inside, so it costs 0. Then fill in the pieces with one cut inside, then two, and so on. The picture below does it for the same stick. Watch the blue and orange cells: they are the two sides, always filled before they are read. The top right cell is the whole stick.

<figure data-figure="pieces"></figure>

Filling a table of stretches, from the smallest to the whole, is called interval dynamic programming.

### Why it is correct

Some cut in a piece must go first, and we try each one. After it, the two sides share no cut and no length. So the cheapest way to do both is the cheapest way to do each, added together.

No simple rule can pick the first cut for us. Take a stick of 8 with cuts at 3, 4 and 5. Cutting at 4, the exact middle, leaves two pieces of 4, for 8 + 4 + 4 = 16. Cutting at 3 first, then at 5, then at 4 costs 8 + 5 + 2 = 15.

### Cost

There are `c + 2` marks, so about `c²/2` pieces, and each tries at most `c` first cuts. That is O(c³) time, under 200,000 tries for 100 cuts. The table takes O(c²) space. The length of the stick makes no difference: only the marks are in the table.
