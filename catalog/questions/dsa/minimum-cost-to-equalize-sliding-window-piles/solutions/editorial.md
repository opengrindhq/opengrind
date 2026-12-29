## Sort each window

A window has thousands of heights it could settle on, and the best one changes as the window moves.

First, fix one window and ask where its piles should meet. Sort them, then pair the shortest with the tallest, the next two, and so on. The picture below does this for the first window of the fourth example.

<figure data-figure="pairs"></figure>

A pair costs the least when the piles meet anywhere between its two heights. The middle pile lies inside every pair, so its height is the cheapest for all of them at once. This middle value is called the **median**. With an even `k` there are two middle piles, and any height between them costs the same. We take the lower one.

So sort each window, read its middle pile, and add up the distances to it.

<figure data-figure="every-window"></figure>

The average is a tempting level, and it is wrong. One tall pile pulls it away from the middle. The picture below runs that idea on the same piles.

<figure data-figure="average-trap"></figure>

Sorting is correct, but slow. With 10,000 piles and `k = 5000`, it sorts 5,000 piles about 5,000 times. That is O(n k log k) time and O(k) space.

## Count heights with a Fenwick tree

When the window moves, one pile leaves and one enters. The rest stay. So keep a record of the window that one pile can update, and that answers two questions fast:

1. How tall is the middle pile?
2. How many piles are at or below that height, and how many dominoes do they hold?

Both ask about all piles up to some height. A **Fenwick tree**, also called a binary indexed tree, is made for that. It groups the heights into blocks, so that a few blocks add up to any such total.

<figure data-figure="blocks"></figure>

We keep two trees, one for the number of piles and one for their dominoes. Each move adds the entering pile and takes out the leaving one.

<figure data-figure="slide"></figure>

### Finding the middle pile

The middle pile is number `(k + 1) // 2` from the shortest. To find its height, try the widest block first. If it holds too few piles to reach the middle one, skip all its heights. If not, the middle pile is inside, so try a block half as wide. Watch the red heights close in on one.

<figure data-figure="walk-to-middle"></figure>

A skipped block never holds the middle pile, and neither does any height above a block we stayed below. So the one height left is the level.

### Pricing the window

Say `low_count` piles are at or below the level, with `low_sum` dominoes. They must end with `level × low_count`, so the difference is what we add. The piles above it work the other way round.

<figure data-figure="price"></figure>

Two mistakes are common. One is to leave the old pile in the trees: on `example-1` the second cost becomes 12 instead of 7. The other is the rank `k // 2`. For an odd `k` that is one pile too low, and `example-1` returns 4 and 9 instead of 3 and 7.

### Cost

Let V be the height of the tallest pile, at most 100,000. A walk through the blocks takes at most 17 steps. Each move makes at most four walks: one pile in, one out, one to find the level and one to price it. The total is O(n log V) time, however large `k` is. The two trees take O(V) space.
