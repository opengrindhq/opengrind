## Scan the pieces for each check

Blocks and obstacles sound like a packing puzzle. But a block may not cross an obstacle, so it must sit inside one free piece of the line.

The obstacles cut the line from 0 to `x` into pieces. The block fits when the widest piece is at least as long as the block. Two ends are easy to forget: the first piece starts at 0, and the last one ends at `x`.

So keep the obstacles in order. For each check, walk them up to `x`, measure every piece and keep the widest. The picture below walks the second example. Watch the last two checks.

<figure data-figure="measure-again"></figure>

It is correct, because no piece is skipped. But nothing is kept between checks. With 50,000 obstacles and 100,000 checks, that is billions of pieces. The time is O(q × n) for `q` queries and `n` obstacles, and the space is O(n).

## Segment tree of widest pieces

One new obstacle cuts only one piece. Everything far from it stays the same. We want to keep the work done for the parts that didn't change.

Cut the line into two halves, and suppose we know the widest piece inside each. That is almost enough. One more piece may cross the cut, from the left half's last obstacle to the right half's first. So each half keeps three numbers: its first obstacle, its last obstacle, and the widest piece between two obstacles inside it. We put an obstacle at 0 before any query, so the first piece needs no special case.

<figure data-figure="join"></figure>

The joined stretch has the same three numbers, so it can be joined again. Keep halving down to single positions, and we get a tree. This is a segment tree: each node stores a summary of one stretch, worked out from its two children.

### Adding an obstacle

An obstacle changes its own leaf and the nodes above it. No other node covers that position. The picture below adds the fourth example's obstacles one by one, starting with the one at 0.

<figure data-figure="add"></figure>

The widest piece at the top goes down as obstacles arrive. That is why each node is joined afresh from its children: keeping the larger of the old and the new number would hold on to a piece that has been cut.

### Answering a check

The top node covers the whole line, and its widest piece may reach past `x`. So take a few nodes that together cover exactly 0 to `x`, and join them from left to right. Two numbers are enough on the way: the widest piece so far and the last obstacle so far. At the end, measure the last piece, from that obstacle up to `x`.

<figure data-figure="check"></figure>

The loop with `lo` and `hi` finds these nodes. It starts at the leaves on both sides of the stretch and climbs one level at a time. It takes a node whenever the node's parent would reach outside the stretch.

### Why nothing is missed

Take any piece that ends at an obstacle. Either it lies inside one of the chosen nodes, whose widest counts it, or it crosses from one node to a later one. Then it runs from the last obstacle so far to that later node's first, and we measure it there. An empty node in between ends nothing. Only the last piece has no obstacle at its end, and it is measured after the loop.

Leaving that one out is the common mistake. In the test `last-gap-trap`, the only piece long enough for a block of 7 runs from the last obstacle, at 3, up to 10.

### Cost

Let `M` be the largest position. The tree has about log M levels. An obstacle rewrites one node on each level, and a check joins at most two per level. So each query takes O(log M) time. The tree holds three numbers for each node, which is O(M) space.
