## Try every assignment

The nearest bike for one worker may be the one a later worker needs most.

The obvious plan is to let each worker in turn take the nearest free bike. The picture below runs it on the test `greedy-trap`. Watch what the first choice leaves for W1.

<figure data-figure="nearest-first"></figure>

W0 saves 2 by grabbing B1, and W1 pays 6 more. A choice that looks best for one worker can't be trusted, so we need to compare totals.

The safe way is to try them all. Give the first worker any bike, the next worker any bike still free, and so on. Once everyone has a bike, compare the total with the least seen so far.

The picture below does this on the second example. Each path down the tree is one assignment.

<figure data-figure="every-assignment"></figure>

This is correct because no assignment is skipped. The cost is the trouble. Ten workers and ten bikes have 3,628,800 assignments. The search scans all `m` bikes at each step, so it takes O(m · m! / (m − n)!) time. Marking the bikes in use takes O(m) space.

## Least totals, one worker at a time

Two of those totals, 2 and 10, used the same bikes, B0 and B1. Only who rode which was different.

Suppose a third worker were waiting. After either one, it would find the same bikes free. So whatever comes next costs the same, and the assignment that stands at 10 can never beat the one at 2.

So we don't need every assignment. **For each set of bikes taken, only the least total matters.**

We don't need to store whose turn it is. Each worker takes one bike, so the number of bikes taken says which worker is next.

In the picture below, each set has a box. Watch the boxes with two bikes: two totals arrive at each, and one is kept.

<figure data-figure="every-set"></figure>

Two workers save little here: nine choices either way. The gain comes when more workers follow, since each box is continued once, not once for every way into it.

### Storing a set as a number

Give each bike one bit, which is 1 once the bike is taken. A whole set then fits in one integer, called a bit mask. Taking B0 and B2 gives binary `101`, which is 5.

Taking a bike turns a bit on, so the number always grows. We go through the masks from 0 upwards. Every way into a mask comes from a smaller one, so its total is final before we go on from it.

This is dynamic programming over subsets, or bitmask DP.

### Where the answer is

The answer is the least total among masks with exactly `n` bits on. It is not in the full mask unless `n` equals `m`. The test `spare-bikes` has two workers and four bikes, so its full mask is never reached and still holds -1.

### Why nothing is missed

Every assignment is a path that adds one bike at a time, starting from the empty set. We try every free bike from every set we reach. A total is dropped only when the same set has one at least as low, and that one can finish in all the same ways.

### Cost

There are `2^m` masks, and each tries at most `m` bikes: O(2^m · m) time and O(2^m) space. For ten workers and ten bikes that is about 10,000 steps, where trying every assignment needs millions.
