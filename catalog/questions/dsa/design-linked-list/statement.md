Design a list of whole numbers. Build it from nodes, each holding a value and a link to the next node. Do not use a library's ready-made linked list.

Implement the `MyLinkedList` class. Positions are counted from 0.

- `MyLinkedList()` makes an empty list.
- `get(index)` returns the value at position `index`, or `-1` if there is no such position.
- `add_at_head(val)` puts `val` in front of every value in the list.
- `add_at_tail(val)` puts `val` after the last value.
- `add_at_index(index, val)` puts `val` at position `index`. The value there and those after it move one place back. If `index` equals the length, `val` goes at the end. If `index` is greater than the length, nothing happens.
- `delete_at_index(index)` removes the value at position `index`. If there is no such position, nothing happens.

The picture shows the calls of the first example, with the values each one is given.

<figure data-figure="question"></figure>

The same value may appear more than once.

## Constraints

- `0 <= index, val <= 1000`
- At most `2000` calls are made to `get`, `add_at_head`, `add_at_tail`, `add_at_index` and `delete_at_index` in total.
