You manage a row of `n` memory units, numbered from 0. All units start out free. A unit in use belongs to one owner, named by an id `mID`. One owner can hold several blocks, and the blocks do not have to sit next to each other.

Build an `Allocator` class with two operations:

- `allocate(size, mID)` looks for the leftmost run of `size` free units that sit next to each other. It marks those units with `mID` and returns the index of the first one. If no such run exists, it returns `-1`.
- `freeMemory(mID)` frees every unit owned by `mID`, even when they came from different blocks. It returns how many units it freed. If `mID` owns nothing, it returns `0`.

The class is built with the constructor `Allocator(n)`.

## Constraints

- `1 <= n <= 1000`
- `1 <= size <= 1000`
- `1 <= mID <= 1000`
- At most 1000 calls are made to `allocate` and `freeMemory` in total.
