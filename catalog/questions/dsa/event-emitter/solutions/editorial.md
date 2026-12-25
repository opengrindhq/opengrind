## One list of every listener

Listeners of many events arrive mixed together, some of them stay for only one emit, and the same id can be added twice.

Start with the plainest thing that works: one list. Each `subscribe` or `once` adds an entry at the end, with the event, the id and a once mark. That mark says whether the listener goes after its next emit. The other three calls read through the list and look for entries of their event.

The picture below runs the second example. Watch the brace, which marks the entries a call read.

<figure data-figure="one-list"></figure>

It is correct. New entries only go at the end, so the entries of any one event are also in the order they were added.

The trouble is the reading. An `off` for `load` reads through the entries of `save`. Suppose 90 events have 1,000 listeners each. That is 90,000 entries, and an `emit` for a tiny event still reads them all. Ten thousand such calls read 900 million entries.

Each `off`, `emit` and `listener_count` takes `O(L)` time, where `L` is the number of listeners of all events together. Space is `O(L)`.

## A list for each event

**A call on one event never needs another event's entries, so give each event a list of its own.** A hash map, which finds a value by its key in about constant time, leads from the event's name to its list.

The picture below runs the first example. Watch the entry marked `once: true` when the first `emit` comes.

<figure data-figure="own-list"></figure>

An `off` reads one list from the front and stops at the first match. The next picture shows the three `off` calls of the second example. The one for `load` finds no list and reads nothing.

<figure data-figure="off-one"></figure>

### Why it's correct

Every add makes a new entry at the end, and removing an entry never reorders the rest. So the list is always in the order added, which is the order `emit` must return. For the same reason, the first match is the earliest one added.

It is tempting to store each id once, as a key, so that `off` needs no search. But an id added three times must run three times, as the test `same-id-three-times` checks. A set of ids would run it once.

An `off` that filters out every copy is wrong too. In the test `off-one-of-two`, one 4 must be left.

### Removing the once listeners

After an `emit`, the marked entries must go. Deleting each one during the walk looks simple. But each delete moves the next entry back, so the walk misses it. The picture below shows it on the test `adjacent-once`.

<figure data-figure="skipped"></figure>

So don't change the list you are walking. Copy out the ids first, then build a new list from the entries that stay. Every entry is looked at once, and none moves.

### Cost

`subscribe` and `once` add at the end, and `listener_count` reads a length. Each takes `O(1)` time on average.

`off` and `emit` take `O(k)` time, where `k` is the number of listeners of that one event. It is at most 1,000 here, however many other events there are. If all listeners share one event, `k` equals `L` and nothing is saved.

Space is `O(L)`, one entry for each listener. A name whose list became empty also stays in the map, and there are at most 1,000 names.
