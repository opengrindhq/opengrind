## Try every removal

One query has to go, but the best one isn't easy to spot. Taking a query back can spoil candles that were at height K. It can also bring other candles down to K.

The simplest way is to try them all. First apply every query to get the full heights. Then, for each query, copy those heights, lower its range by one, and count the candles at K.

The picture below uses six candles, K = 1 and the queries `[1, 4]`, `[2, 4]` and `[3, 5]`. The top line has every query applied. Each step fills the line you get without one query. Watch the green candles, the ones at height K.

<figure data-figure="try-each"></figure>

This is correct, because every possible removal is tried. But each one reads the whole line of candles. With 100,000 queries and 100,000 candles, that is 10 billion reads. The time is O(N × Q) and the space is O(N).

## Prefix sums over the heights

Look at the picture above again. Each line is the top line with one range lowered by one. So only two kinds of candle inside the range matter:

- A candle at K drops below it. It leaves the count.
- A candle at K + 1 drops to K. It joins the count.

Every other candle inside ends somewhere else, and candles outside don't move. So the count after a removal is the count before it, minus the K candles inside, plus the K + 1 candles inside. We need the full heights, then a fast way to count both kinds in a range.

### The heights, from their changes

Raising every candle of every query is slow when the ranges are long. But inside a query, nothing changes from one candle to the next. The line goes up at `L` and comes back down just after `R`. So we write only those two changes.

<figure data-figure="changes"></figure>

This list of changes is called a difference array. It has room for one box past the last candle, because a query that ends at candle N drops there.

### Two running counts

Now walk the line once. Adding each change to the height before it gives the next height. On the same walk, keep two running counts: how many candles so far are at K, and how many are at K + 1.

In the picture, green means K and orange means K + 1. Watch each count grow only under its own colour.

<figure data-figure="totals"></figure>

Running counts like these are called prefix sums.

### Each query from four reads

The count up to `R`, minus the count just before `L`, is the count inside the range. Two reads give the K candles and two more give the K + 1 candles. The length of the range no longer matters.

<figure data-figure="removal"></figure>

The three removals give 2, 3 and 1, the same as trying them in full. The answer is 3.

### Why it's correct

A removal lowers each candle in its range by exactly one. So a candle ends at K only if it was at K outside the range, or at K + 1 inside it. The sum counts exactly those, for every query, and we keep the largest.

The easy mistake is to subtract the candles that leave and forget the ones that arrive. On `rise-into-k-trap`, with queries `[1, 2]`, `[2, 3]`, `[1, 3]` and K = 1, that returns 0. The right answer is 2.

Another mistake is to start the best from the count with every query applied. One query must go, even when every removal makes things worse. On `far-apart-singles` that returns 2, but the answer is 1.

### Cost

Writing the changes takes two steps for each query. The walk takes constant work for each candle, and each removal takes four reads. That is O(N + Q) time. The changes, heights and two counts each hold about N numbers, so the space is O(N).
