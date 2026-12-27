## Search a plain queue

A queue knows who is first. It doesn't know who else is in it, and here two of the three calls ask exactly that. `contains` asks it openly. `enqueue` asks it too, because it must refuse a value that is already waiting.

The simplest way is to look. Keep the values in a list in arrival order, and remember where the front is. `dequeue` takes the front value and moves the front on by one. `enqueue` and `contains` read the waiting values one by one.

The picture below runs the third example, one call per step. The brace shows how many values each call reads.

<figure data-figure="search-line"></figure>

Every answer is right. But an `enqueue` that succeeds, or a `contains` that finds nothing, reads the whole queue.

That is O(n) time per call, where `n` is the number of values waiting. With nearly 50,000 values waiting and 50,000 lookups, it can take over two billion reads. The list also keeps values that have left, so its space is O(m) for the `m` values that ever joined.

## Ordered map queue

We need two things: arrival order, and a quick answer to "is this value here?". A hash map gives the second. It works out from a key where that key is kept, so it finds a key in one step on average.

The insight is that one structure can do both jobs. An ordered map is a hash map that also remembers the order its keys were added. Make each waiting value a key. Then the first key is the front of the queue, and a new key joins at the back.

The picture below runs the same calls. Watch `contains(60)`: it read four values before, and now it goes straight to one key.

<figure data-figure="one-lookup"></figure>

Python calls this map `OrderedDict`, and Java has `LinkedHashSet` for keys alone. Inside both, the keys are joined in a doubly linked list: each one links to the key before it and the key after it. To remove the front, the map changes the links beside it. No other key has to move.

A JavaScript `Map` keeps its keys in order too. C++ has no such map, so its code keeps a queue for the order and a hash set for the lookup. Every change must then be made to both.

### Why it's correct

A key is added only at the back and removed only from the front, so the keys always stand in arrival order. A refused value changes nothing, so it keeps its place. A value is a key exactly while it is waiting, so the lookup is always right.

Three near-misses break this:

- **Removing the last key.** The newest value then leaves first. The test `pop-newest-trap` adds 5, 6 and 7, and the first to leave must be 5.
- **Remembering a value after it leaves.** With a separate set, it is easy to forget to remove the value there. In `readd-after-leave`, 2 leaves and must be allowed to join again.
- **Moving a repeat to the back.** In the first example, the second 4 is refused, and the first 4 must still leave before 9.

### Cost

Each call does a lookup and at most one change at an end of the queue. That is O(1) time per call on average. The map holds only the values waiting, so the space is O(n).
