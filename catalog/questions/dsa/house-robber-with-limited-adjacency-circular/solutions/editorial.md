## Try every set of positions

On a circle, every position has two neighbours, and the last position touches the first. So a choice made at the end can break a rule at the start.

The plain way is to check every set of positions. The rule about runs comes down to one count. Look at each position and the next one around the circle, and count the couples where both are chosen. A run of two gives one couple. A run of three gives at least two. So a set is allowed when that count is at most one.

Keep the largest total among the allowed sets. This is correct, because every choice is one of the sets. But `n` positions make 2^n sets, and each takes `n` steps to check. That is O(2^n · n) time and O(1) space. It can't finish at 100,000 positions.

## Split on the first position, then solve a line

Suppose the values stood in a straight row. Then we could walk them once and build on earlier totals. This is dynamic programming: each new total comes from a few totals already worked out.

What must we remember? The next value may be chosen only if the run before it has room. So at each position we need two facts: how long the run ending here is, and whether the one pair is used. That gives five cases, each with its best total:

- No pair yet: this position is out, or chosen alone.
- It is the second of the pair.
- The pair was used earlier: this position is out, or chosen alone.

The code keeps these in `dp[k][r]`: `k` pairs used, and a run of length `r` ending here.

The picture below walks the fourth example this way, as if the two ends did not touch. An arrow shows the earlier total that a choice adds to.

<figure data-figure="row-trap"></figure>

The row's best is 24, but it takes both position 5 and position 0. On the circle they touch and form a second pair. The real answer is 21.

The straight row fails only where its ends meet. So settle that place first. Position 0 has four allowed fates:

1. It is left out.
2. It is chosen, and both neighbours are left out.
3. It is paired with position 1. Positions 2 and `n - 1` must then stay out.
4. It is paired with position `n - 1`. Positions 1 and `n - 2` must then stay out.

Once position 0 and its neighbours are settled, the positions still free form a straight row. Nothing chosen outside it touches it. So the row rule above is right for it. In the last two cases the pair is already used, so the free row may hold no pair.

The next picture takes the four cases in turn. Watch which positions are settled, and how the free row adds to them.

<figure data-figure="four-cases"></figure>

Leaving out position 0 gives 18. Pairing it with position 5 gives 8 + 6 + 7 = 21, the answer.

### Why nothing is missed

Every allowed choice treats position 0 in exactly one of the four ways. In each, the row rule keeps the best total for every state the free row can end in, so it finds that case's best. And every total it finds is allowed, because the gaps around the settled positions are kept. The largest of the four is the answer.

### The traps

Solving the circle as one straight row breaks on `[5, 5, 5, 5]`. It takes three fives for 15, but they form a run of three around the circle. The answer is 10.

Forgetting the pair across the wrap breaks on `[10000, 0, 0, 10000]`. The two large values touch and may be taken together for 20000. Without that case the result is 10000.

With three positions, some free rows are empty. An empty row adds 0.

### The cost

There are four rows of at most `n` positions, and each position updates a fixed number of totals. That is O(n) time. Only the totals for the position before are kept, and each row is read in place, so the space is O(1).
