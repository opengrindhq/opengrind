## Scan every record on each query

A price can be corrected at any time, so an answer that was right a moment ago may be wrong now.

The simplest way to stay right is to keep only the records. Store them in a dictionary, a table that finds a price by its timestamp. An update writes one entry, and a correction replaces the old price. Each query then reads every record.

The picture below steps through the fourth example, one call at a time. A brace marks a read of all the records.

<figure data-figure="scan"></figure>

Watch the queries. They read the same records again and again, because nothing is remembered between calls.

This is always right. But with n timestamps, each query takes O(n) time. With 50,000 updates and 50,000 queries, that can be 2.5 billion reads. Space is O(n).

## Two heaps with outdated entries skipped

The current price is the easy part. No timestamp is ever removed, so the latest one can only move forward. Keep it in a variable. Then `current` reads one record.

The highest price is harder. The tempting idea is to keep the highest and lowest prices seen so far. The picture below runs that idea on the test that breaks it. Watch what happens when time 4 is corrected.

<figure data-figure="kept-highest"></figure>

One kept price can't tell us the next one down. So we need every price, with the highest always at hand. That is a max-heap. Its front is the largest entry, and adding or removing one takes O(log n). A min-heap does the same for the lowest.

A correction leaves the old price somewhere inside both heaps, and finding it there would be another scan. So don't look for it. **An outdated price can only do harm from the front, so check it there.** Each entry is a pair, a price with its timestamp. Before we trust the front, we ask the dictionary whether that timestamp still has that price. If not, drop the pair and look at the next one.

This is called lazy deletion. The picture below runs it on the fourth example. A crossed-out price is out of date.

<figure data-figure="two-heaps"></figure>

Follow the crossed-out 50. In the high heap it reaches the front, so `maximum` drops it. In the low heap it stays behind 10, and `minimum` never needs to look at it.

### Why it is correct

Every update puts its pair into both heaps, and we drop only pairs that disagree with the dictionary. So the pair for every current record is always in both. When the front of the high heap agrees with the dictionary, it is a current price. Nothing behind it is higher, so it is the highest. The low heap works the same way.

The check must repeat until the front agrees, because several outdated pairs can be waiting there. Skipping the check fails the `correct-to-lower-max` test: it returns 30, and the answer is 20.

### Cost

Let n be the number of updates. Each one adds a pair to two heaps, in O(log n) time.

One query may drop many pairs. But each pair is dropped at most once from each heap, so all the queries together drop at most 2n. Averaged over the calls, `maximum` and `minimum` take O(log n) time. A cost averaged this way is called amortised. `current` takes O(1).

Outdated pairs may stay in the heaps to the end, so space is O(n) for n updates.
