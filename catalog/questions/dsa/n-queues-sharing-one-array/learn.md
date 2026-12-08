## Pattern

Several queues share one fixed pool of slots, so the hard part is reusing slots. Each queue keeps its own front and back, and the pool keeps track of what is free.

## Key insight

Any unused slot can serve any queue. So an enqueue only has to ask whether any slot is free, and a short chain of unused slots answers that in constant time.

## Questions that lead there

1. When exactly must an enqueue fail? Can an empty queue ever cause that?
2. If queue 0 is full and queue 1 is empty, can queue 1 still take a value? Why?
3. After a dequeue, how many slots are in use? Does the number of past enqueues still matter?
4. If you had to search the array for a free slot on every enqueue, what would one call cost?
5. What if you kept a record of the unused slots, and each dequeue added to it?
6. Which record makes both taking a slot and returning one cheap?

## Traps

- **Splitting the array evenly.** Ask whether an idle queue's room can help a busy one. Let them run `one-queue-hogs`.
- **Counting every enqueue.** Ask what a dequeue does to the number of slots in use. Let them run `reuse-trap`.
- **Forgetting to clear the back of an emptied queue.** Ask what the next enqueue links to once the queue has been drained. Let them run `min-size-refill`.
- **Mishandling a dequeue on an empty queue.** Ask what the front of a queue that never held anything points to. Let them run `one-slot-empty-first`.

## Prerequisites

- Queues and first in, first out order.
- Linked structures stored in arrays, with indices in place of pointers.
