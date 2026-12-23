## Walk back from the newest entry

A get can ask about the past, so the newest value of a key is not always the answer. If we keep only that one, the older answers are lost. On the test `trap-latest-only`, `foo` is `bar` from time 1 and `bar2` from time 4. A get at time 2 must still return `bar`.

So we keep every value with its time. A hash map leads from each key to its own list of entries. A set adds an entry at the end of that list.

To answer a get, start at the newest entry and walk back. Skip each entry stored after the time asked for. The first one that is not too late is the answer, because everything before it is older.

The picture below runs the fourth example, one call per step. Watch the brace on each get: it covers every entry read.

<figure data-figure="scan"></figure>

This is correct, but a get for an early time reads almost the whole list. With 100,000 sets and 100,000 gets on one key, that adds up to billions of reads. A get takes O(n) time, for n entries on that key. A set takes O(1) on average, and the space is O(total sets).

## Look at the middle time

Every set comes with a larger timestamp than the one before. So each key's list is already sorted by time, and we never have to sort it. In a sorted list, one look at the middle settles a whole side.

- **The middle time is after the query.** It is too late, and every time after it is later still. Drop them all.
- **The middle time is not after the query.** It is the best so far. Every time before it is older, so drop those. Only a later time could be better.

This is binary search. We keep the times in one list and the values in another, in the same order. The search runs on the times, and the place it finds gives the value.

The picture below runs the three gets for `lamp` in the fourth example. Watch the blue times, the ones still to look at. When none is left, the green time is the answer. If nothing is green, the answer is an empty string.

<figure data-figure="halving"></figure>

### Why it is correct

In the code, every time before `lo` is at or before the query, and every time from `hi` on is after it. Each look moves one of them and keeps both facts true. When they meet, `lo` counts the times that are not too late. The last of those is at `lo - 1`, and it is the latest. If `lo` is 0, there is none.

The trap is stopping at the wrong side. Many people search for the first time at or after the query. On `trap-next-not-prev`, `a` is `x` from time 1 and `y` from time 5. A get at time 3 then finds time 5 and returns `y`. But `y` was not stored yet, so the answer is `x`.

Python's `bisect_right` and C++'s `upper_bound` do this same search. They stop at the same place `lo` ends on, so you still step back one place.

### Cost

Each look halves the times that are left, so a get takes O(log n) time. For 100,000 entries that is at most 17 looks. A set adds to the end of two lists, which is O(1) on average. Nothing is thrown away, so the space is O(total sets).
