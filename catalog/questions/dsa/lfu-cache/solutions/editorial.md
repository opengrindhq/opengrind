## Scan for the least used key

Finding a key is easy: a hash map, a table that finds a key's entry in one step on average, does it. The hard part is knowing which key to remove. Its count must be the lowest, and among equals its last use must be the oldest. Every call can change that.

The simplest way keeps three things for each key: its value, its use count and the time of its last use. The time comes from a counter that goes up by one at each use. When a new key arrives and the cache is full, read every key. Pick the lowest count, and break ties by the oldest last use.

The picture below steps through the fourth example, one call at a time. Watch the first table when a key has to go: every row is read, and one is crossed out.

<figure data-figure="scan"></figure>

This is the rule itself, so it is always right. But each removal reads the whole cache. With 10,000 keys stored and 200,000 calls, that can be over a billion reads. A put that removes a key takes O(capacity) time. Any other call takes O(1) on average. Space is O(capacity).

## Group keys by count, in order of use

The scan forgets everything it learned and starts again at the next removal. We can keep the keys in order instead, because one use changes very little. It raises one count by exactly one.

So keep a column of keys for each count, with the oldest use on top. A used key leaves its column and joins the bottom of the next one. It joins at the bottom because it is now the latest use there. No other key moves.

The key to remove is then the top key in the column of the lowest count. We keep that lowest count in a variable. It changes in only two cases:

- A new key comes in. Its count is 1, so the lowest count is 1.
- A use takes the last key out of the lowest column. That key has just landed in the next column, so the lowest count goes up by one.

The picture below runs the same example. Watch the key marked next to go: when a put needs room, it leaves and nothing is searched.

<figure data-figure="count-columns"></figure>

A map from each key to its count says which column the key is in. Each column must also give up a key from its middle in one step. A doubly linked list does that when a map finds the key's node. Python's `OrderedDict` and Java's `LinkedHashSet` are built that way, and a JavaScript `Set` also keeps its keys in order.

### Why it is correct

Within a column, keys join only at the bottom, at the moment they are used. So each column stays in order of last use. The lowest count always names a column that holds a key, by the two cases above. Its top key is therefore the one the rule asks for.

Both halves of the rule matter. A cache that looks only at recency removes a key used three times and fails `lru-only-trap`. One that breaks ties by which key arrived first fails `fifo-tie-trap`. And a put on a key already there is a use: `counts-after-rewrite` has a tie that depends on it.

### Cost

Each call does a fixed number of map and column changes, so it takes O(1) time on average. Every stored key has one value, one count and one place in a column. Empty columns are deleted, so space is O(capacity).
