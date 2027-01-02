## Try every order of the locks

Each break makes the sword stronger, so the order matters. What's hard is choosing which locks get the weak sword.

One lock is easy to price. Divide its strength by the factor and round up, because a part of a minute still costs a whole one. A lock of strength 5 at factor 2 takes 3 minutes.

The obvious plan is to break whichever lock is quickest right now. The picture below runs it on the test `cheapest-first-trap`. Watch the last two rows.

<figure data-figure="cheapest-first"></figure>

Lock 9 takes 3 minutes at factor 3 and still 3 at factor 4. Lock 4 drops from 2 to 1 by waiting. The quickest lock used the turn that lock 9 should have had, so the plan returns 7 instead of 6.

A choice that looks best now can't be trusted. The safe way is to try every order and compare full totals. The picture below does this on the first example, where each path down the tree is one order.

<figure data-figure="every-order"></figure>

It is correct because no order is skipped. There are `n!` orders, and the search scans all `n` locks at each step, so it takes O(n! · n) time. It keeps one order at a time, which is O(n) space.

With 8 locks that is 40,320 orders, which still runs in time. With 12 locks it would be 479 million. We can do far less work.

## Least time for each set of broken locks

Look at the orange boxes in the last step above. One path broke 1 then 4 and spent 3 minutes. The other broke 4 then 1 and spent 5.

From there, both have the same work left: lock 5 at factor 3. The path at 5 can never beat the path at 3. **For each set of broken locks, only the least total matters.**

The factor needs no storing. It is 1 plus `k` for each broken lock, so the size of the set gives it.

### Storing a set as a number

Give each lock one bit, which is 1 once that lock is broken. The whole set then fits in one integer, called a bit mask. Breaking locks 0 and 2 gives binary `101`, which is 5.

The bits stand for positions, not strengths. In the test `two-equal-locks`, both locks have strength 4, and each needs its own bit.

Breaking a lock turns a bit on, so the mask always grows. We take the masks from 0 upwards. Every way into a mask comes from a smaller one, so its total is final before we go on from it.

In the picture below, each set has a box with its mask. Watch the boxes for two locks: two totals arrive at each, and one goes on.

<figure data-figure="every-set"></figure>

The answer is the total in the last box, where every lock is broken. This is dynamic programming over subsets, or bitmask DP.

### Why nothing is missed

Every order is a path that adds one lock at a time, starting from the empty set. We try every unbroken lock from every set. A total is dropped only when the same set has one at least as low, and that one can finish in all the same ways.

Rounding must go up. On the first example, rounding down returns 4, but the answer is 5.

### Cost

There are `2^n` masks, and each tries at most `n` locks. That is O(2^n · n) time and O(2^n) space. For 8 locks it means 1,024 breaks to price, where the tree of every order has 109,600.
