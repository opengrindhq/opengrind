## Pattern

A fixed block of slots, with an index for the front and a count of items, where the index wraps past the end.

## Key insight

Nothing has to move. When the front item leaves, its slot is free for the next add, and the index for the next add wraps around to reach it. A count tells you which slots are in use, which also separates a full queue from an empty one.

## Questions that lead there

1. When the front item leaves, what is free at the front of the storage? Could the next item use it without moving the others?
2. If the storage has k slots and the queue has k items, where is the next free slot? What happens if the index goes past the last slot?
3. How can a queue whose front and back meet be either full or empty? What extra fact removes the doubt?
4. What should `rear` return when nothing is in the queue? What does it read if it does not check first?
5. Why does a list that removes from its front cost more than this layout?

## Traps

- **Keeping one slot empty.** A queue that treats the back meeting the front as full holds one item too few. Let them run `fill-exactly`.
- **Reading an empty queue.** Rear must not return an old value after every item has left. Let them run `rear-after-empty`.
- **Forgetting to wrap.** An index that runs past the last slot loses the freed space. Let them run `wrap-reuse`.
- **Confusing zero with empty.** A stored 0 is a real value, and -1 is the only sign of nothing. Let them run `zero-values`.

## Prerequisites

- Arrays and index arithmetic.
- The modulo operation for wrapping an index.
