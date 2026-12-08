Design a list of whole numbers. Build it from nodes, each holding a value and a link to the next node. Do not use a library's ready-made linked list.

Write the class `MyLinkedList`. Positions are counted from 0.

- `MyLinkedList()` creates an empty list.
- `get(index)` returns the value at position `index`, or -1 if `index` is not a valid position.
- `add_at_head(val)` puts `val` in front of every value already in the list.
- `add_at_tail(val)` puts `val` after the last value.
- `add_at_index(index, val)` puts `val` at position `index`, so the old value there moves one place back. If `index` equals the length, `val` goes at the end. If `index` is greater than the length, nothing happens.
- `delete_at_index(index)` removes the value at position `index`, if that position is valid. Otherwise nothing happens.

## Constraints

- `0 <= index, val <= 1000`
- At most 2000 calls in total are made to `get`, `add_at_head`, `add_at_tail`, `add_at_index` and `delete_at_index`.
