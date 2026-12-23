## Scan each index's history

A read can ask about any save, however old. But the array keeps changing after a save is taken.

The first idea is to copy the whole array at every `snap`. Reads are then instant. But with 50,000 elements and 25,000 saves, that is 1.25 billion numbers. Most of them repeat the copy before.

**An element's value can only change in a `set`. So write down the sets, and copy nothing.** Each element gets its own list of entries. An entry is a value and the save it belongs to, which is the next save to be taken. The list starts with a 0 for save 0.

- `set` adds an entry at the end. If the newest entry is for the same save, the new value replaces it, because no read can ask for the old one.
- `snap` only moves the counter on.

The picture below runs the fourth example. Watch the two saves in a row: nothing is written for the second one.

<figure data-figure="changes"></figure>

Full copies at the five saves would hold 15 numbers. The three lists hold seven entries.

That leaves the read. A save with no entry of its own shows whatever was there before. So the answer is the newest entry whose save is at or before `snap_id`. The simple way to find it is to walk back from the newest entry.

<figure data-figure="scan"></figure>

The entry for save 0 is always there, so the walk always finds an answer. An element that was never set reads 0.

With `n` elements, the space is O(n + number of `set` calls). `set` and `snap` are O(1). A `get` is O(h), where `h` is the number of entries for that element. If one element is set after every save, `h` reaches thousands, and every old read walks almost all of it.

## Binary search each index's history

Look at the saves under the entries: 0, 1, 3, 4, 5. The counter never goes down and new entries go on the end, so every list is already sorted.

**One look at a middle entry therefore settles a whole side.** If its save is after `snap_id`, so is everything to its right. If not, everything to its left is older, so it can't be the newest one we want.

The picture below does the same read again. The walk needed four looks. Watch how many entries each look crosses out.

<figure data-figure="halve"></figure>

Halving a sorted list like this is called binary search.

### Why it finds the right entry

The entry at `lo` is always at or before `snap_id`. It starts as the entry for save 0, and it only moves to an entry we have checked. Everything past `hi` is too late. So when `lo` and `hi` meet, that entry is the newest one the save can show.

Two near-misses to avoid:

- **Taking the first entry at or after `snap_id`.** The test `trap-between-snaps` sets 3, saves twice, sets 6 and saves again. A read at save 1 should return 3, but this code returns 6.
- **Rounding the middle down.** With two entries left, the middle is then `lo` itself. If that entry is not too late, `lo` stays put and the loop never ends. So the code rounds up, with `(lo + hi + 1) / 2`.

### Cost

Each look halves the entries left, so a `get` is O(log h). `set` and `snap` are still O(1). The entries are the same as before, so the space is still O(n + number of `set` calls).
