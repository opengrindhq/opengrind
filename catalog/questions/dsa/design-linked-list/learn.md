## Pattern

A list you build from linked nodes, where the cost of an operation depends on where it happens. The work is in the edges: the front, the end and the bounds.

## Key insight

Give the list a placeholder in front of the first value, so the front is handled like every other position. Keep a pointer to the last node and a count of values. Then the most common operations take constant time, and the rest walk only as far as their position.

## Questions that lead there

1. Which operations need to find a position before they can change anything?
2. Which operation is expensive when you have only the front of the list? How could you make it cheap?
3. When the last value is removed, what should the end pointer point to?
4. What happens when the list is empty? Which pointer does an add at the tail change?
5. How do you tell whether an index is valid for read, insert and delete, and are the bounds the same for each?

## Traps

- **Insert at the length.** The statement says an index equal to the length appends. Let them run `insert-at-end`.
- **Delete at the length.** An index equal to the length is not valid for a delete. Let them run `delete-at-end`.
- **Tail after a head insert.** Adding at the front of an empty list also makes that value the last one. Let them run `head-then-tail`.
- **Tail after delete.** Removing the last value must move the tail back. Let them run `tail-after-delete`.

## Prerequisites

- Singly linked nodes: a value and a link to the next node.
- Walking a list with a loop, and relinking one node past another.
- Keeping a count in step with each change.
