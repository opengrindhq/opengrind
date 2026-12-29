## Check every pair

The number of roads touching one junction is easy to count. The hard part is a pair: a road between the two is in both of their counts.

So for junctions `a` and `b`, add their two road counts. Then take off the roads they share, once. That is the load of the pair.

The simplest way works this out for every pair and counts the loads above the query. The picture below does it for the first example. Each cell of the grid is one pair. Watch junctions 1 and 3: they touch 5 and 2 roads, but share 2, so their load is 5. That is not more than 5, so the pair doesn't count.

<figure data-figure="every-pair"></figure>

It is correct, because each pair gets its true load. But 20,000 junctions make about 200 million pairs, and there can be 20 queries. That is O(n² × q) time for `q` queries, which is too slow. The space is O(n + e) for `e` roads.

## Sort the road counts and sweep

Most pairs share no road. There are at most `e` joined pairs, one for each road. For every other pair, the load is simply the sum of two road counts.

So do it in two parts. First count every pair by its plain sum. Then correct the joined pairs.

### Count by plain sum

Sort the road counts. Put `lo` on the smallest and `hi` on the largest, and add the two:

- **Above the query:** `lo` is the smallest partner `hi` has left. Every other partner gives a sum at least as big. Count all `hi - lo` pairs at once, then move `hi` down.
- **Not above it:** `hi` is the largest partner `lo` has left. No partner gives `lo` a bigger sum. Rule them all out, then move `lo` up.

Moving two ends inward like this is called two pointers. The picture below runs it on the same junctions. Watch the grid: one sum settles the rest of a row or a column.

<figure data-figure="sweep"></figure>

Four sums settled all ten pairs. But the sweep counted 5 pairs, and the answer is 3.

### Find the mistakes

A shared road makes a plain sum too big, never too small. So the sweep misses no pair, but it can count a joined pair whose true load is not above the query.

The picture below goes through the joined pairs. Watch for a row that turns from green to blue. That pair's plain sum is above the query, and its load isn't.

<figure data-figure="joined-pairs"></figure>

Two rows do that: junctions 1 and 3, and junctions 2 and 4.

### Correct every query quickly

There can be 100,000 joined pairs, and we don't want to read them all for each query. We only need how many are mistakes, not which ones.

So keep the plain sums in one sorted list and the true loads in another. Binary search, which halves a sorted list at each look, finds how many values are above the query. The difference between the two counts is the number of mistakes.

<figure data-figure="take-away"></figure>

### Why it is exact

The sweep settles each pair once, by its plain sum. A joined pair whose load is above the query has a plain sum above it too. So the second count is always part of the first, and the difference is exactly the pairs to remove.

Skipping the correction fails on the test `star-with-hub`. The middle junction has 4 roads and each outer one has 1. Their plain sum is 5, but their load is 4. For the query 4, the plain sums give 4 pairs and the answer is 0.

### Cost

Sorting takes O(n log n) for the road counts and O(e log e) for the two lists. Each query then takes one sweep, O(n), and two binary searches, O(log e). The total is O(n log n + e log e + q × (n + log e)) time.

The road counts and the joined pairs take O(n + e) space.
