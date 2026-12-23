## Scan every interval for every query

Many intervals may hold a query, and only the smallest one counts. Nothing in the input says which one that is.

The direct way is to look at them all. For each query, go through every interval, skip those that don't contain it, and keep the smallest size among the rest. If none contained it, the answer is -1.

The picture below runs this on the fourth example. The orange stripe stands on the current query, and an interval contains it when its line crosses the stripe. Watch the grid: every query after the first fills its row by looking at the same intervals again.

<figure data-figure="every-check"></figure>

This is correct, because no interval is skipped. But it takes O(n × m) time for `n` intervals and `m` queries. At 100,000 of each, that is 10 billion checks. It needs O(1) space beyond the answers.

## Sweep the queries with a min-heap

The queries are all known before we start, so we may answer them in any order. Take them from smallest to largest. Now an interval that has ended before one query can't contain any query that comes later.

The picture below shows this at query 10. Everything still to come is in the shaded part.

<figure data-figure="ended"></figure>

So each interval joins once, when the queries reach its start, and leaves for good once it has ended. Among those that have joined, we want the smallest one that is still open. A min-heap, a collection that always has its smallest item in front, gives us that. We order it by size and store each interval's right end beside its size.

For each query, do three things:

1. Push every interval that starts at or before the query.
2. Pop the front while it ended before the query.
3. If anything is left, the front's size is the answer. If not, the answer is -1.

Moving along the number line like this, and handling things as we meet them, is called a sweep. The picture below runs it on the same example. Watch the heap when the stripe reaches 10: three intervals go, one after another, before the front can be trusted.

<figure data-figure="sweep"></figure>

### Why the front is right

After the popping stops, the front started at or before the query and ends at or after it. So it contains the query. Every interval that contains the query is also in the heap: it has started, and only ended intervals are ever popped. The front is the smallest item in the heap, so none of them is smaller.

An ended interval may sit behind the front for a while. That is harmless, because we only read the front. If it ever gets there, it is popped before we answer.

### What goes wrong

- **Popping only once.** Take `[1, 1]`, `[1, 2]` and `[1, 10]` with the query 3. Two intervals have ended. Pop only one and the front is `[1, 2]`, so the code returns 2. The answer is 10. Use a loop, not an `if`.
- **Losing the order.** We answer the queries in sorted order, but must return them in the order given. So sort the positions of the queries, not the values, and write each answer at its own position.

### Cost

Sorting takes O(n log n) for the intervals and O(m log m) for the queries. Each interval is pushed once and popped at most once, at O(log n) each. The total is O(n log n + m log m) time. The sorted lists and the heap take O(n + m) space.
