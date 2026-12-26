## Try every triple

The three nodes can sit anywhere in the tree. They need not touch, so there is no path to follow from one to the next.

But a sum needs only the values, not where the nodes hang. So walk the tree once and write every value in a list. The picture below shows the second example, with three of its nodes in blue.

<figure data-figure="collect"></figure>

Each node gets one position in the list. Three different nodes are now three different positions, even when their values are equal.

The simplest search adds up every triple of positions. The next picture runs it with `x = 30`. Watch how many cells one sum settles.

<figure data-figure="every-triple"></figure>

No triple is skipped, so the answer is right. But each sum settles only its own triple. A tree of 1,000 nodes has about 166 million triples. That is O(N³) time, with O(N) space for the list.

## Fix one value and search the rest

Put the values in order, and one sum can settle many triples at once.

Fix one value. The other two must make `x` minus that value, which the code calls `target`. Look only at later positions. Put `low` on the smallest value there and `high` on the largest, and add that pair:

- **Too small:** `low` already has the largest partner it can have. It is finished, so move `low` up.
- **Too large:** `high` already has the smallest partner it can have. It is finished, so move `high` down.
- **Equal to the target:** this pair and the fixed value make `x`. Return true.

When `low` and `high` meet, no pair is left, so fix the next value.

On the first example the code stops at its first sum, because 1 + 3 + 14 = 18. That shows no move, so suppose 3 is fixed instead. Watch what a sum that is too large does to the rest of its column.

<figure data-figure="one-fixed"></figure>

Now the whole search, on the same tree the first search used. Every sum here is too small, so only `low` moves, and each sum rules out the rest of its row.

<figure data-figure="sweep"></figure>

This is called sorting plus two pointers from opposite ends.

### Why it's correct

A value is dropped only when its best remaining partner fails, so no working pair is lost. Take any three nodes that make `x`. When the first of them in order is fixed, the other two are both in play. The search reaches them, unless it has already returned true.

`low` starts just after the fixed value and stops before `high`. So one node is never used twice.

### Three mistakes

**Assuming the root is one of the three.** Nothing in the question says so. The picture below shows `root-trap`, where the answer lies below the root.

<figure data-figure="always-root"></figure>

**Using one node twice.** On `reuse-trap`, the tree 5, 1, 2 with `x = 15`, adding the 5 three times gives 15. There is only one 5, so the answer is false.

**Dropping repeated values.** On `dup-trap`, the tree 3, 3, 4 with `x = 10`, a set keeps only 3 and 4. But the two 3s are different nodes, so the answer is true.

### Cost

The walk visits each node once, and sorting takes O(N log N). For each fixed value, every sum moves `low` or `high` one position closer. So one fixed value costs at most N sums, and all of them cost O(N²) time. For 1,000 nodes that is at most 498,501 sums. The list and the stack for the walk take O(N) space.
