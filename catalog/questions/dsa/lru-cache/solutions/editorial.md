## Keep a list in recency order and scan it

A cache has two jobs on every call. It must find a key, and it must know which key was used longest ago. That second key is the least recently used one, and it goes when a new key needs room.

The simplest way keeps every entry in one list, least recently used first. A call that uses a key takes its entry out and puts it back at the end. So the front entry is always the one used longest ago, and eviction drops it.

The picture below steps through the first example, one call at a time. A brace marks the entries each call reads before it finds its key, or fails to.

<figure data-figure="scan"></figure>

Watch `get(5)`. Key 5 sits at the front, the next to go. The get moves it to the end, so the put of 8 drops 6 instead.

It is always right. But every call reads the list from the front, up to the whole cache. With 3,000 keys and 200,000 calls, that is hundreds of millions of reads. Time is O(capacity) per call, and space is O(capacity).

## Hash map plus a doubly linked list

The list was slow at one job only: finding a key. A hash map, a table that finds a key's entry in one step on average, does that job. But a map keeps no order of use. So keep both, and let each do one job.

The map takes each key to a node. The nodes are linked in a list, most recently used first. Each node holds links to the node before it and the node after it, so it is a doubly linked list. With both links, a node can be cut out and put back at the front by changing a few links, with no search.

Two extra nodes, called sentinels, sit at the ends: head before the most recent node, tail after the least recent. They hold no key, and the picture leaves them out. With them, every real node has a node on each side, so cutting one out never needs a special case.

- `get` finds the node through the map, moves it to the front and returns its value. A key not in the map gives -1.
- `put` on a key already there replaces the value and moves its node to the front.
- `put` on a new key, when the cache is full, first drops the node before tail. It removes that key from the map too. Then it adds the new node at the front.

The picture below runs this on the first example. The map is on the left, the linked nodes on the right. When a call finds its key, an arrow runs from the map straight to the node. Watch the node marked next to go: `get(5)` takes it to the front, so `put(8, 80)` drops 6.

<figure data-figure="map-and-list"></figure>

### Why it is correct

Every call that uses a key moves its node to the front. So the nodes stay in order of last use, and the one before tail is always the one used longest ago. The map always holds exactly the keys in the list, because every add and every drop changes both.

Two traps break that order. A get must count as a use: the `get-keeps-key` test catches a cache that only reads the value. A put on a key already there must count too: the `put-refreshes-key` test catches one that only replaces the value. And that put needs no room, so it must not drop anything: `overwrite-on-full-cache` checks that.

### Cost

A call does one map lookup and a fixed number of link changes. That is O(1) time per call on average. The map and the list hold at most `capacity` nodes, so space is O(capacity).
