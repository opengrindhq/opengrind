## Split on the first point's partner

One rope is easy to place. The trouble is that every rope limits where the others can go.

We could list every pairing and throw away those with a crossing. With 20 points there are already 654,729,075 pairings, and `n` goes up to 1998. We have to count without listing.

So start with one point. Point 0 is tied to someone in every pairing. Look at what its rope does to the rest.

<figure data-figure="sides"></figure>

The rope closes off two sides. A rope from one side to the other would have to cross it, so each side pairs up on its own. That also rules out half the partners. Point 0 can only be tied to 1, 3, 5 and so on, because any other choice leaves an odd number of points on each side, and one of them would have nobody to pair with.

Now each side is the same question again. Its points still stand in order, so they act like points on a smaller circle. Only how many there are matters.

How do the counts of the two sides combine? The picture below shows ten points with 0 tied to 5.

<figure data-figure="multiply"></figure>

The two sides never affect each other, so their counts multiply. That gives the pairings for one partner. Add this up over every partner of point 0.

Both sides are smaller than the whole circle. So count the pairings for 0 ropes, then 1 rope, then 2, and keep each count in a box. This is dynamic programming, and the row of boxes is its table.

Step through the picture, which runs on 6 points. Each step takes one circle and reads two boxes, blue for one side and orange for the other. Watch that both boxes are always filled before they are needed.

<figure data-figure="fill"></figure>

The last row is 2 + 1 + 2 = 5, the answer.

### Why it's correct

Every pairing ties point 0 to exactly one partner. So trying every partner misses no pairing and counts none twice.

An empty side counts as one way, not zero. There is nothing to tie, and that is a complete pairing. If box 0 starts at 0, every product is 0, and `example-1` returns 0 instead of 2.

### Cost

With `m = n / 2` ropes, box `r` takes `r` multiplications. That makes `m(m + 1) / 2` in all, about 500,000 for the largest `n`. So the time is O(n²). The boxes take O(n) space.

### The closed form, and its trap

These counts are the Catalan numbers: the number of ways to choose `m` items from `2m`, divided by `m + 1`. It is tempting to compute that choice modulo 1000000007 and then divide.

That fails. A remainder no longer divides the way the full number did. With 34 points, the choice is 2,333,606,220, which leaves 333,606,206. Dividing by 18 gives 18,533,678, but the answer is 129,644,790. To divide after taking a remainder, multiply by the modular inverse of `m + 1` instead. The table avoids this, because it only adds and multiplies.
