You manage a row of `n` memory units, numbered from 0. All units start out free. A unit in use belongs to one owner, named by an id `m_id`. One owner can hold several blocks, and they don't have to sit next to each other.

Build an `Allocator` class:

- `Allocator(n)` creates a row of `n` free units.
- `allocate(size, m_id)` finds the leftmost block of `size` free units that sit side by side. It gives those units to `m_id` and returns the index of the first one. If there is no such block, it changes nothing and returns `-1`.
- `free_memory(m_id)` frees every unit owned by `m_id`, whichever blocks they came from. It returns how many units it freed, or `0` if `m_id` owns none.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 1000`
- `1 <= size <= 1000`, so `size` can be larger than `n`
- `1 <= m_id <= 1000`
- At most 1000 calls are made to `allocate` and `free_memory` in total.
