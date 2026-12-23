Build an array of fixed length that can be saved and read later as it was at any save.

Write a class `SnapshotArray`:

- `SnapshotArray(length)` makes the array. Every element starts at 0.
- `set(index, val)` changes the element at `index` to `val`.
- `snap()` saves the array as it is now and returns the number of that save. The first save is number 0, the next is 1, and so on.
- `get(index, snap_id)` returns the value the element at `index` had when save `snap_id` was taken.

A `set` made after a save never changes what that save shows. If an element is set several times before a save, the save shows the last value.

The picture below shows the calls of the first example. Element 2 is 7 at save 0 and 9 at save 1, so the first two reads return 7 and 9. Element 0 was never set, so the last read returns 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= length <= 5 * 10^4`
- `0 <= index < length`
- `0 <= val <= 10^9`
- `0 <= snap_id <` the number of `snap` calls made so far
- At most `5 * 10^4` calls in total are made to `set`, `snap` and `get`.
