## Count in a map, scan on every query

Counting is easy. A hash map, a table that finds a key's entry in one step on average, holds each key's count. The hard part is knowing which key has the highest or the lowest count, because every `inc` and `dec` can change that.

The simplest way is to look. For each query, read every count and keep the best one. When a count drops to 0, delete the key, so no query can return it.

The picture below steps through the fourth example. Watch what turns blue at the two queries: every count is read each time.

<figure data-figure="scan"></figure>

It is correct, because each query compares every stored key. But suppose 25,000 calls store different keys and 25,000 more are queries. That is 625 million reads. An `inc` or `dec` takes O(1) time on average, and a query takes O(n), for n stored keys. Space is O(n).

Remembering only the current highest and lowest key doesn't fix it. When `dec` takes the lowest key away, which key is the next lowest? In `zero-count-trap` that key has to be found again, and we are back to a scan.

## Keep a bucket for each count, linked in order

One call changes very little. It moves one key's count by exactly 1.

So group the keys by count: one bucket for each count in use, holding the keys with that count. Link the buckets from the lowest count to the highest. A key whose count changes by 1 can only move to the bucket next door, or to a new bucket put in right there. Nothing has to be sorted, and nothing has to be searched.

The first bucket always holds the lowest keys, and the last holds the highest. A second part, a map from each key to its bucket, tells us where a key is now.

The picture below runs the same example. Each step shows the buckets before the call and after it. Watch the bucket in grey, which the key leaves, and the one in green, which it joins.

<figure data-figure="buckets"></figure>

The buckets form a doubly linked list: each one links to the next and to the one before. That lets us put a bucket in, or take one out, by changing the links beside it.

The code also keeps an empty bucket at each end, never drawn here. These are called sentinels. The one at the front has count 0, so a new key moves from count 0 to count 1 like any other `inc`.

### Why it is correct

A new bucket goes in only between two neighbours, and only when neither already has its count. So the buckets stay in order. An emptied bucket is taken out at once, so the first and last buckets always hold a key to return.

Two slips break this:

- Joining the next bucket without checking its count. In `example-1`, `dog` arrives when the only bucket is for count 2. It needs a new bucket for count 1.
- Leaving an empty bucket in the list. In `example-2`, a query then finds a bucket with no key in it.

### Cost

Each call looks at a fixed number of buckets and changes a fixed number of links, set entries and map entries. That is O(1) time on average. Every bucket holds at least one key, so space is O(n).

One detail depends on the language, and it can break O(1). Python's `set` and Java's `HashSet` don't shrink when keys leave. Taking any key from a set that was once large can then step over many empty slots. An `OrderedDict` in Python, or a `LinkedHashSet` in Java, links its keys together and avoids that.
