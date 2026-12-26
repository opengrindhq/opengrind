## Shared array with a chain of free slots

One array has to act as many queues. Any queue may take any free slot, so the values of different queues end up mixed together. That leaves two hard questions. Which slot is free? And which slot holds the front of a queue?

The simplest way is to scan. Store each value with its queue and a number that says how old it is. `enqueue` then looks through the slots for a free one, and `dequeue` looks through all of them for the oldest value of its queue. This is correct, but one call can read all `s` slots. With 100,000 slots and 100,000 calls, that is up to 10 billion reads.

Both scans look for something we already knew. A `dequeue` knows which slot it has just emptied. An `enqueue` knows which slot it has just put behind another. **So let each slot remember one more number, `next`: the slot that comes after it.**

In a queue, `next` leads from the front towards the back. `head[m]` is the front slot of queue `m`, and `tail[m]` is its back slot. A free slot has no use for that number yet, so we link the free slots the same way. `free` is where their chain starts. This is called a free list.

- `enqueue` takes the slot at `free` and moves `free` on to that slot's `next`. The slot goes behind `tail[m]` and becomes the new tail.
- `dequeue` takes the slot at `head[m]` and moves `head[m]` on to that slot's `next`. The slot goes to the front of the free chain.

The picture below runs the first example, one call per step. Watch slot 0: it leaves the free chain, becomes the head of queue 0, and comes back.

<figure data-figure="chain"></figure>

A `next` of `-1` ends a chain. So `free` at `-1` means the array is full, and `head[m]` at `-1` means queue `m` is empty. The second example meets both. There, a slot freed by queue 0 goes on to serve queue 1.

<figure data-figure="chain-full"></figure>

### Why it's correct

Every slot is on exactly one chain: the free chain, or one queue's. A call that succeeds moves one slot from the front of one chain to another chain. Any other call moves nothing. So `enqueue` fails only when no slot is free.

Values join a queue at the tail and leave at the head, and `next` keeps the order in between. So the head is always the oldest value.

One case is easy to miss. When a `dequeue` empties a queue, `tail[m]` must go back to `-1`. Otherwise the next `enqueue` links behind a slot the queue no longer owns, and `head[m]` stays at `-1`. On `min-size-refill`, the value 4 is stored and never found again.

### Two shortcuts that fail

Giving each queue an equal part of the array needs no links. But a busy queue then can't use the free slots of an idle one. On `one-queue-hogs`, the third `enqueue` is refused with half the array free.

<figure data-figure="even-split"></figure>

Counting every `enqueue` needs no free chain. But a slot that a `dequeue` emptied never comes back. On `reuse-trap`, an `enqueue` is refused although the three slots hold only two values.

<figure data-figure="never-back"></figure>

### Cost

Each call reads and writes a few numbers, however many slots there are. So each call takes O(1) time. The constructor links the slots in O(s) and sets the heads and tails in O(n). The two numbers per slot and two per queue take O(s + n) space.
