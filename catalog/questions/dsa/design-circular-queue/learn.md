## Pattern

A ring buffer: a fixed row of slots, with the slot of the front item and a count of items, where a slot past the end wraps to the start.

## Key insight

Items only have to move if the front must stay at place 0. Let the front move instead. The queue is then the `count` slots that start at `head`, and the slots freed at the start are used again by wrapping past the end.

## Questions that lead there

1. Show `question`. Which end does an item join, and which end does it leave from?
2. What is the simplest thing to store the items in? What does each call do then?
3. When the front item leaves that list, what happens to the others? Show `shifting`, then step to the first `de_queue`.
4. Why do they have to move? What if the front didn't have to be at place 0?
5. If the items stay put, what must you remember to find the front, and to find the next free slot?
6. The last slot is taken, but the first one has been freed. Where should the next item go? Which sum gets you there?
7. Now show `fixed-slots`, then step through it. Before each add, ask for the slot.
8. Could you keep the two ends and drop the count? What do they look like when the queue is empty, and when it is full? Show `wasted-slot`.
9. After an item leaves, what is still written in its slot? Show `old-value`.

## Traps

- **Keeping one slot empty.** Calling the queue full when the next free slot is one behind the front holds one item too few. Let them run `fill-exactly`.
- **Reading an empty queue.** Rear must not return an old value after every item has left. Let them run `rear-after-empty`.
- **Forgetting to wrap.** A slot number that runs past the end never uses the freed slots. Let them run `wrap-reuse`.
- **Confusing zero with empty.** A stored 0 is a real value. Only the count says whether the queue is empty. Let them run `zero-values`.

## Prerequisites

- Arrays and index arithmetic.
- The remainder operation, `%`.
