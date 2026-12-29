There are `n` guests and `n` service slots, numbered 1 to `n`. `happiness[i]` is guest `i`'s happiness value: the slot number that would suit that guest exactly. Several guests can have the same value, and the values come in no particular order.

Each guest gets one slot, and no two guests share a slot. A guest served at slot `x` has unhappiness `|happiness[i] - x|`, the gap between the slot they want and the slot they get.

Return the smallest possible total unhappiness over all the guests.

<figure data-figure="question"></figure>

## Constraints

- `1 <= happiness.length <= 1000`
- `1 <= happiness[i] <= happiness.length`
