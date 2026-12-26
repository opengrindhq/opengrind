## Pattern

Many queues share one array of slots. Each slot remembers which slot comes after it, so every queue is a chain of slots, and so are the free slots.

## Key insight

Every slot is on exactly one chain: the free chain, or one queue's. An enqueue moves the first free slot behind a queue's tail. A dequeue moves a queue's head slot to the front of the free chain. Both know where to work, so nothing is ever scanned.

## Questions that lead there

1. Show `question`. What does each call return? Which calls leave a slot free again?
2. When exactly must an enqueue fail? Can an empty queue ever be refused?
3. What is the least each slot must remember, so that you can find the front of any queue with a scan?
4. There are 100,000 slots and 100,000 calls. What does a scan on every call cost?
5. When a dequeue empties a slot, what do you know at that moment that the next enqueue will scan for?
6. A queue holds two values and you take the first. What did the slot of the first value need to remember?
7. What one extra number per slot could hold that answer? What could the same number mean while the slot is free?
8. Why does the number lead from the front to the back, and not the other way? What would a dequeue be missing?
9. Show `chain`, then step through it. Stop at `enqueue(9, 0)`. Which slot's arrow changed, and why did you need the tail to find it?
10. In the same picture, which chain is slot 0 on after each call? Can a slot ever be on two chains, or on none?
11. Show `chain-full`. What does `free` hold once the last slot is taken? Which queue gets the slot that queue 0 gave back?
12. When a dequeue takes a queue's only value, what must happen to the tail?
13. What does one call cost now? What does the constructor cost?

## Traps

- **An equal part of the array for each queue.** Ask: "One queue is busy and the rest are idle. What happens to the idle slots?" Let them run `one-queue-hogs`, then show the picture where each queue gets its own part.
- **Counting every enqueue and never taking a slot back.** Ask: "A dequeue has just emptied a slot. Who will use it?" Let them run `reuse-trap`, then show the picture where a freed slot is never used again.
- **Leaving the old tail when a queue empties.** Ask: "The queue is empty. Which slot will the next enqueue link behind?" Let them run `min-size-refill`.
- **Writing a slot's next before reading the old one.** Ask: "After this line, how do you find the second free slot?" Let them run `example-1`.
- **Taking from an empty queue.** Ask: "What does the head hold when the queue has nothing?" Let them run `one-slot-empty-first`.
- **Adding when no slot is free.** Ask: "What does free hold after the last slot is taken?" Let them run `example-2`.

## Prerequisites

- A queue: the first value added is the first one taken.
- Arrays whose numbers are positions in another array.
- Keeping state in a class across several calls.
