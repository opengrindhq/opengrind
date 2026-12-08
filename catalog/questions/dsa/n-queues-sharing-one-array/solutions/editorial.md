## One chain for all unused slots

The array is shared, so an enqueue only needs to know whether any slot is free, and a dequeue only needs to give its slot back. Keep every unused slot on one chain. Each slot has a `next` link. At the start, slot 0 links to slot 1, slot 1 to slot 2, and so on. `freeSlot` points at the first unused slot.

Each queue keeps two indices: `head[m]` is its front slot and `tail[m]` its back slot. Both are -1 when the queue is empty. The queue's elements are linked through the same `next` values.

enqueue takes the first slot off the chain, stores the value, and links it after the queue's tail. If the chain is empty, every slot is in use, so it returns false.

dequeue reads the front slot's value, moves `head[m]` along its link, and pushes that slot back onto the chain. If the queue becomes empty, `tail[m]` resets to -1.

Each call does a fixed amount of work: O(1) time per call. Space is O(s + n).

A simpler design gives each queue its own block of s / n slots. It is easy to write, but it refuses an enqueue while other slots sit unused.

Walkthrough on example 1, with n = 2 and s = 5. The chain starts 0, 1, 2, 3, 4.

| Call | Result | Queue 0 | Queue 1 | Unused slots |
|---|---|---|---|---|
| enqueue 4 to 0 | true | [4] in slot 0 | empty | 1, 2, 3, 4 |
| enqueue 7 to 1 | true | [4] | [7] in slot 1 | 2, 3, 4 |
| enqueue 9 to 0 | true | [4, 9] | [7] | 3, 4 |
| dequeue 0 | 4 | [9] | [7] | 0, 3, 4 |
| dequeue 1 | 7 | [9] | empty | 1, 0, 3, 4 |
| dequeue 1 | -1 | [9] | empty | 1, 0, 3, 4 |

Every call touches a constant number of links, so the whole run is linear in the number of calls.
