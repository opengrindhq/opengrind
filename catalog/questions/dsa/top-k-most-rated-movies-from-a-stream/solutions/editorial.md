## Sort on every top call

One rating changes one count. The hard part is `top()`, which needs the best movies in order each time.

The simplest answer is to keep a count for each movie and sort on demand. `rate` adds one to a count. `top` sorts every movie by count, then by name, and returns the first `k`.

The picture below runs the fourth example, with `k = 2`. Watch the bottom row: it holds every movie, though only two are returned.

<figure data-figure="sort-all"></figure>

This is correct, because every movie is compared on every call. A rating takes O(1) time. A call to `top` takes O(m log m), where `m` is the number of rated movies. With 3,000 movies and 10,000 calls to `top`, that is hundreds of millions of steps. Space is O(m).

## Lazy heap of ratings

A tempting fix is to store only the best `k` movies, each with its count. But a stored count goes out of date when the movie is rated again. The picture below runs that idea on the test `stale-heap-trap`. Watch the red entries.

<figure data-figure="old-counts"></figure>

It lost `a`, the leader at that moment, by trusting an old count. So we keep every entry, and check each one before we trust it.

The entries go in a heap: a structure that keeps its best entry in front, and takes O(log size) time to add an entry or remove the front one. Here "best" means the higher count, then the smaller name.

Each rating adds a new entry with the movie's new count. The movie's older entry could be anywhere in the heap, so we leave it there. The counts map always knows the truth.

**An old entry can do harm only when it reaches the front, and one look at the map exposes it there.** So `top` takes the front entry and compares its count with the map. If they agree, it keeps the entry. If they differ, it throws the entry away. It stops when it has kept `k`, or when the heap is empty.

The picture below shows each of those looks on the fourth example.

<figure data-figure="front-check"></figure>

At the end, the kept entries go back into the heap. They are still up to date, and the next call may need them.

Here is the whole test, one call at a time. The red entry left at the end, `heat 1`, was never in front.

<figure data-figure="whole-test"></figure>

Leaving old entries in place and removing them only when they reach the front is called lazy deletion.

### Why it's correct

Every rated movie has exactly one up-to-date entry in the heap: its latest. We throw away only entries that disagree with the map, and we put the kept ones back. So no movie is ever lost.

Up-to-date entries leave the heap best first, by count and then by name. That is exactly the order `top` must return.

Without the check, the fourth example returns `alien` twice. Counts only go up, so an old entry always comes out after the movie's up-to-date one. It would take the place of `dune`.

### Cost

Let `s` be the number of entries in the heap. A rating adds one entry, in O(log s) time.

A call to `top` keeps at most `k` entries and puts them back, in O(k log s) time. It also pays O(log s) for each old entry it throws away. One call may throw away many, but each entry is thrown away only once. So all the calls together throw away fewer entries than there were ratings.

Space is O(r) for `r` ratings, since each rating adds one entry.
