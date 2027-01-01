## Try every pick, then link the left out

Every point needs a link, on both sides. It is easy to serve one group and forget the other.

Say every first-group point takes its cheapest link. Some second-group points may be left out, and linking them afterwards can cost a lot. On `cost = [[2, 5], [3, 9]]` both A points take B0 for 2 + 3. Then B1 needs a link of its own for 5, which makes 10. The answer is 8.

So try every pick, not only the cheapest one. Each first-group point picks one second-group point. Once all have picked, each point left out adds its own cheapest link.

The picture below shows all four picks for that example, one column each. The first column is the cheapest-first idea.

<figure data-figure="every-pick"></figure>

This never misses the answer. Take any cheapest set of links and keep one link for each first-group point. Any other link in it must be there for a second-group point that the kept links leave out. Such a point takes its cheapest link, which is what we add.

The trouble is the count. Each of `size1` points has `size2` choices, so there are `size2^size1` picks. At 12 and 12 that is about 9 trillion. The time is O(size2^size1 · size1 · size2), and the space is O(size1 + size2).

## Track which second-group points are linked

Look at the two middle columns again. Both link B0 and B1, one for 11 and one for 8. Suppose a third A point were waiting. It would find the same B points linked either way, so it would pay the same from there. The 11 can never catch up with the 8.

**For each set of linked second-group points, only the least total matters.** Who made each link can be forgotten.

So keep one box for each set, and take the first group one point at a time. On its turn, a point does one of two things:

- It adds one or more new points to the set, each at its own price.
- It adds none. It still needs a link, so it pays for its cheapest one.

There is no need to link the left-out points at the end. The first-group point that would serve one of them buys that link on its own turn.

In the picture below, the upper row is the totals before a point's turn, and the lower row is the totals after it. Watch box `B0 B1` during A1's turn: three totals compete for it, and 8 stays.

<figure data-figure="every-set"></figure>

### Storing a set as a number

Give each second-group point one bit, which is 1 when the point is in the set. Each set then fits in one integer, called a bitmask. The set of B0 and B1 is binary `11`, which is 3. The answer is in the box whose bits are all 1.

Filling a best total for every subset like this is called bitmask dynamic programming, or bitmask DP.

### Why it's correct

Every valid set of links can be built by taking the first-group points in order. Each one adds the new points it links, or pays for at least its cheapest link. We try every such step from every box. A total is dropped only when the same box has one at least as low, and that one can finish in all the same ways.

Two near-misses break it. If a point that adds nothing also pays nothing, `example-1` returns 3 instead of 7. If a point may add only one new link per turn, `one-point-two-links` returns 11 instead of 4, because there one point has to serve two.

### Cost

There are `2^size2` boxes, and each first-group point tries `size2` links from each. That is O(size1 · size2 · 2^size2) time: about 590,000 steps at the largest size. Two rows of boxes are kept, so the space is O(2^size2).
