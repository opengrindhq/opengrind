## Keep a sorted list of pieces, and rebuild it on every call

Store the tracked numbers as stretches: sorted pairs of a start and an end, each one fully tracked. Numbers themselves are never stored, since the range is up to a billion wide.

On each call, walk the whole list and rebuild it. An add merges every stretch that overlaps or touches the new range. A remove keeps the parts of each stretch that lie outside the removed range. A query checks whether one stretch covers the range.

This is correct. Each call costs time proportional to the number of stretches, and with up to 10,000 calls that can add up.

## Keep sorted, separate pieces and binary-search them

Keep the stretches sorted and make sure no two of them overlap or touch. Touching stretches are merged on add, because a query across their join must be true.

Because the stretches are disjoint and sorted, their ends are sorted too. That gives two facts:

- For a query, the only stretch that can cover `left` is the last one starting at or before `left`. One binary search finds it.
- For an add or remove, the stretches that overlap or touch the range are one run in the list. Two binary searches find both ends of the run. The run is replaced by at most two new pieces for a remove, or one merged piece for an add.

Walk the first example, `add [2, 8)`, `add [8, 12)`, `query [3, 11)`, `query [1, 3)`, `remove [5, 6)`, `query [2, 5)`:

| Call | Pieces after the call | Answer |
|---|---|---|
| add [2, 8) | [2, 8) | |
| add [8, 12) | [2, 12): the two touch, so they merge | |
| query [3, 11) | [2, 12) | true |
| query [1, 3) | [2, 12): nothing starts at or before 1 | false |
| remove [5, 6) | [2, 5), [6, 12) | |
| query [2, 5) | [2, 5), [6, 12) | true |

Each call is a binary search and a splice, so O(log n) to find the place. Inserting or removing in a list shifts its later entries, which is O(n) in the worst case. That is the cost to keep in mind when the list grows large.
