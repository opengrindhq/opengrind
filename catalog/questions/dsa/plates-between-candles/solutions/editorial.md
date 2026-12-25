## Scan the part of the row for each query

A plate counts only if a candle comes after it, inside the query. When we meet a plate, we can't know that yet.

So let it wait. Walk the query from left to right and skip plates until the first candle. After that, each plate joins a group that waits. When the next candle arrives, the whole group has a candle on both sides, so add it to the total. Plates still waiting at the end never count.

The picture below walks one query. Watch the blue plates turn green when a candle closes them.

<figure data-figure="one-walk"></figure>

This is correct, but look at what several queries do. In the next picture, four queries share one row, and blue marks each place read.

<figure data-figure="every-scan"></figure>

After the first query, every read is a repeat. With `n` places and `q` queries, this takes O(n × q) time. At the limits that can be 10 billion reads. The walk itself keeps only two numbers and a flag, so the extra space is O(1).

## Use running counts and the nearest candles

Look at one query again. Which of its candles matter? Only the first and the last one inside it.

A plate before the first candle has none on its left. A plate after the last has none on its right. Every plate between the two has both, whatever stands in the middle. The picture below finds that pair for each query.

<figure data-figure="two-candles"></figure>

So a query needs two things: its outer candles, and the number of plates between them. The row never changes, so we can work out both for every place before the first query.

Start with the plates. `plates_before[i]` is how many plates come before index `i`. Each entry is the one before it, plus 1 if we just passed a plate.

<figure data-figure="count-plates"></figure>

Next, the candles. `next_candle[i]` is the first candle at or after index `i`. Fill it from right to left: a candle writes its own index, and a plate copies the entry on its right.

<figure data-figure="fill-next"></figure>

`prev_candle[i]` is the mirror image, the last candle at or before `i`. Fill it from left to right, with -1 for no candle.

Now no query has to walk. Let `a` be `next_candle[l]` and `b` be `prev_candle[r]`. The plates before `b`, minus the plates up to `a`, are the plates between them. In the list, that is `plates_before[b] - plates_before[a + 1]`. Stored totals that we subtract like this are called prefix sums.

<figure data-figure="look-up"></figure>

### Why it's correct

`a` is never before `l`, and `b` is never after `r`. So when `a < b`, both candles are inside the query, and they are its first and last. When `a` equals `b`, the query has one candle. When `a > b`, it has none. Neither case has a pair, so the answer is 0. The values that stand for no candle, `n` and -1, also fail `a < b`, so they need no check of their own.

The search from the left end must go forward. The picture below searches back from `l`, and finds a candle outside the query.

<figure data-figure="outside"></figure>

### Cost

Filling the three lists takes one pass each, so O(n) time and O(n) space. Each query is at most four lookups and a subtraction. For `q` queries the total is O(n + q) time.
