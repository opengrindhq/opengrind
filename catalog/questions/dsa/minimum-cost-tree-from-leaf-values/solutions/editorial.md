## Try every split

The order of the leaves is fixed, but the shape of the tree isn't, and the shape decides the cost. The leaves `[4, 2, 6]` make a tree of cost 36 and one of cost 32. We can't tell which leaves to join first.

So start at the root. It splits the leaves into a left part and a right part. We don't know where, so try every place. Solve each part in the same way, then add the root's own cost: the largest leaf on the left times the largest on the right. A leaf alone costs 0.

The picture below does this for `[4, 2, 6]`. Each box is a range of positions. At the last step, look for boxes that ask for the same range again.

<figure data-figure="every-split"></figure>

It is correct, because every tree splits somewhere at its root. But each extra leaf triples the number of boxes, so `n` leaves take O(3ⁿ) time. That is hopeless at 40 leaves. The calls go at most `n` deep, and use O(n) space.

## Dynamic programming over ranges

There are not many different ranges. Each has a first and a last position, so there are about `n²/2`. Solve each one once and write its cost down.

Both sides of a split are shorter than the range itself. So fill a table from short ranges to long ones. The picture below fills it for the second example. Watch the blue and orange cells: they are always filled before they are read.

<figure data-figure="ranges"></figure>

The largest leaf of every range is worked out before we start, so each split takes constant work. This way of filling a table is called interval dynamic programming.

There are about `n²/2` ranges, and each tries fewer than `n` splits. That is O(n³) time and O(n²) space, which is quick enough for 40 leaves. But it still weighs up every split, and we can do without that.

## Decreasing stack

Stop looking at whole trees, and ask what one leaf costs. A join multiplies the largest leaves of two groups. After it, the smaller of the two never counts again. So every leaf but the largest is used up exactly once.

What is the least it can pay for that? The picture below asks this about the 6 in the fourth example.

<figure data-figure="least-price"></figure>

So a leaf's least price is itself times the smaller of two leaves: the nearest one at least as large on its left, and the nearest on its right. If every leaf can pay its least price in one tree, that tree is the cheapest.

One pass does it. Keep the leaves still waiting on a stack, largest at the bottom. When a leaf arrives that is at least as large as the top, both neighbours of the top are known. One is under it on the stack, and the other is arriving. Pop it, and charge it the smaller of the two.

Watch the row of prices in the picture below. Each leaf pays once, and is then crossed out.

<figure data-figure="stack-walk"></figure>

This is called a monotonic stack, because its values only ever fall from bottom to top.

### Why it is the cheapest

Each pop joins a leaf's group with the group beside it, so the pops together build a real tree. In it, every leaf pays its least price. No tree can do better on any leaf, so none can do better in total.

### Two near misses

- Joining the smallest leaf to its right neighbour, whatever that is. On `[4, 2, 6]` the 2 pays 12 when it could pay 8, and the total is 36, not 32.
- Forgetting the leaves still on the stack at the end. On `[6, 5, 4, 3, 2, 1]` nothing is popped during the pass, so the code would return 0. The answer is 70.

### Cost

Each leaf is pushed once and popped at most once. That is O(n) time. The stack holds up to `n` leaves, so it is O(n) space.
