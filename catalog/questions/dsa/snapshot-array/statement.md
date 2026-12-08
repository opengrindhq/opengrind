Build a structure that holds an array of a fixed length and can remember what its values were at earlier moments.

Every element starts at 0. The structure supports three operations:

- `set(index, val)` changes the element at `index` to `val`.
- `snap()` saves the current state and returns the number of that save. The first save is number 0, the next is 1, and so on.
- `get(index, snap_id)` returns the value the element at `index` had when save number `snap_id` was taken.

## Constraints

- `1 <= length <= 5 * 10^4`
- `0 <= index < length`
- `0 <= val <= 10^9`
- `0 <= snap_id <` the number of `snap` calls made so far
- At most `5 * 10^4` calls in total are made to `set`, `snap` and `get`.
