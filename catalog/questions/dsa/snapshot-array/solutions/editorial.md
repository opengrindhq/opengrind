## Scan each index's history

Copying the whole array on every snap is simple but costs length times snaps in time and memory, and most elements don't change between two snaps. So store only the changes. For each index, keep a list of `(snap id, value)` pairs, one per moment it was set.

`get(index, snap_id)` walks that list from the newest pair back, and returns the first value whose snap id is at or before `snap_id`. If the list has no such pair, the element was never set by then, so it reads 0. Each get costs time proportional to the number of changes at that index: O(h).

## Binary search each index's history

The snap ids in one index's list are added in increasing order, so the list is sorted. `get` can binary search for the last id at or before `snap_id`.

`set` looks at the last pair. If it has the current snap id, the new value replaces it, because only the last set made before the next snap is what that snapshot shows. Otherwise, it appends a pair. `snap` only moves the counter on. `get` costs O(log h), and `set` and `snap` cost O(1).

Walk through the second example, `length = 3`:

| Call | Index 1 pairs | Returns |
|---|---|---|
| set(1, 4) | (0, 4) | |
| snap() | (0, 4) | 0 |
| snap() | (0, 4) | 1 |
| set(1, 8) | (0, 4), (2, 8) | |
| snap() | (0, 4), (2, 8) | 2 |
| get(1, 0) | | 4 |
| get(1, 2) | | 8 |

The last pair at or before snap 2 is (2, 8), so it returns 8.

Scan: O(h) per get, O(n + number of set calls) space. Binary search: O(log h) per get, O(n + number of set calls) space.
