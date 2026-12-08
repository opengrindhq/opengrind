## Add to each bottom item right away

Keep the items in a list. An increment adds `val` to the bottom `k` items, one by one. Push and pop are plain list operations. An increment costs O(k), so each call is at most O(1000) work here, and the whole sequence is at most about a million additions. That is fast enough at these limits, so this is a fair answer.

## Store one pending amount per item, and carry it down on pop

Keep a second list, `extra`, with one number per item. `extra[i]` means: add this to the item at position `i`, and to every item below it. An increment with `k` only needs one write: it adds `val` to `extra[min(k, size) - 1]`, so it costs O(1).

To pop, the top item's real value is its own value plus `extra[top]`, since nothing above it can owe anything. Before the top leaves, its entry must still reach the item below, so add it to `extra[top - 1]`.

Walk through example 2 with `max_size = 3`:

| Call | items | extra | Returns |
|---|---|---|---|
| push(5) | [5] | [0] | |
| increment(3, 2) | [5] | [2] | |
| push(6), push(1) | [5, 6, 1] | [2, 0, 0] | |
| push(8) | full, ignored | | |
| pop() | [5, 6] | [2, 0] | 1 |
| pop() | [5] | [2] | 6 |
| increment(1, 100) | [5] | [102] | |
| pop() | [] | [] | 107 |

Every call is O(1), so the cost of the whole design does not grow with the number of items.
