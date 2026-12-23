## Keep a list and search it on every call

A random pick wants the values side by side, so that one random position gives one value. But the same list gives no hint of where a given value is, so `remove` has to look for it.

Start with the list alone. `insert` searches it, and adds the value at the end if it isn't there. `remove` searches it too, then takes the value out. The values after it shift one place left, so no gap is left behind.

The picture below runs the fourth example, one call per step. Watch the brace on each remove: it marks the values that had to shift.

<figure data-figure="scan"></figure>

It is always right, and `get_random` is quick. But every insert and remove may read the whole list. The largest test fills the set with 20,000 values, then removes and inserts 40,000 times each. That adds up to over a billion steps. An insert or a remove takes O(n) time for n values, `get_random` takes O(1), and the space is O(n).

## A list plus a map from value to position

Two things were slow: finding a value, and closing the gap it leaves.

Finding is a job for a hash map, a table that finds a key's entry in one step on average. The key is the value, and its entry is the value's position in the list. So the map also answers "is it in the set?" without reading the list.

Closing the gap is the harder part. Shifting is only needed to keep the values in order, and a set has no order. So any value may fill the gap. The last one is the best choice, because taking it off the end leaves no new gap.

The picture below shows only the four removes of the fourth example, one per step. The upper row is the list before the remove, the lower row the list after it. The first remove takes the last value, so there is no gap. On the second, watch the last value take the crossed-out place, and its entry in the map change with it.

<figure data-figure="fill-gap"></figure>

This is often called swap and pop. Only one value moves, however long the list is.

The next picture runs the whole example with both parts working together. Look at `remove(8)` and `remove(9)`: the second finds 9 at the position the first one gave it.

<figure data-figure="every-call"></figure>

### Why it is correct

After every call, two things hold. The list has no gaps, and the map gives the right position of every value in it. An insert adds to the end and records that position. A remove changes one slot at most, and records the one value that moved.

So `get_random` can pick any position from 0 to the last. Each value sits in exactly one position, which makes them all equally likely.

Two mistakes break this:

- **Not recording the move.** The map then sends the next remove to the wrong slot. The test `moved-position` removes a value that has just moved.
- **Filling a gap that isn't there.** When the removed value is the last one, taking it off the end finishes the job. The first remove in the picture of removes shows it. Code that writes anyway goes past the end of the list, and `remove-last-value` catches it.

### Cost

Each call does a fixed number of map lookups and list changes at the end or at one position. That is O(1) time on average. It is an average because a hash map, and a list that grows, are now and then slower for one call. The list and the map each hold every value once, so the space is O(n).
