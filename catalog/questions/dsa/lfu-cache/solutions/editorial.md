## Scan for the least used key

Keep each key with its value, its use count and the time it was last used. When the cache is full and a new key arrives, look at every key, pick the one with the lowest count, and break ties by the oldest use. Remove it, then store the new key with a count of 1.

The rule is simple and correct, but each eviction reads every key. With a large cache and many writes that evict, the work per call is O(capacity). `get` and `put` on a key already in the cache are O(1).

## Group keys by count, in order of use

Keep two maps by key: one for the value, one for the use count. Keep a third map from each count to the keys that have that count, in the order they were last used. A use moves the key from its count's group to the group one higher, at the back, because it is now the most recently used at that count. The lowest count is tracked as well.

The key to remove is always the front of the lowest group. When a key leaves the lowest group and the group is empty, the lowest count moves up by one, since the key has moved to the group just above. A new key starts at count 1, so the lowest count becomes 1.

Walk through example 1 with capacity 2. Put 5 and 6, both at count 1, in the group for 1 with 5 first. `get(5)` moves 5 to count 2. `put(7)` is full, so the front of the lowest group, key 6, is removed, and 7 joins count 1. `get(6)` returns -1 and `get(7)` returns 70.

Each call does a fixed number of map and list steps, so the time per call is O(1) on average, and the space is O(capacity).
