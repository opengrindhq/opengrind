## Flip the stack on every read

A queue gives out its oldest value first. A stack gives out its newest. The value `pop` needs is at the bottom, and a stack only lets us take the top.

A second stack fixes that. Move every value onto a helper, one at a time. The newest crosses first and ends at the bottom. The oldest crosses last and ends on top, ready to take.

The picture below runs both `pop` calls of the first example. Watch the order turn over, and what the second `pop` has to do.

<figure data-figure="flip"></figure>

After each read we move the values back, which restores the first order. So new values can still be pushed on top.

The next picture runs the fourth example, one call per step. The tinted calls had to move values.

<figure data-figure="every-read"></figure>

Every answer is right, but each `pop` or `peek` moves every value out, and the ones that stay come back. That is O(n) time per read, for `n` values held. The two stacks take O(n) space.

## Move only when the outbox is empty

The waste is in moving the values back. Once they are flipped, they are already in the order they should leave.

So leave them there. Keep two stacks for good. New values go on the inbox. Values leave from the top of the outbox. When `pop` or `peek` finds the outbox empty, it moves the whole inbox across. When the outbox holds a value, it moves nothing.

The picture below runs the same calls. Watch `push(3)`: it waits in the inbox while 6 and 1 are still in the outbox.

<figure data-figure="two-stacks"></figure>

Five calls moved values before. Now only two do.

### Why it's correct

Every value in the outbox arrived before every value in the inbox. The outbox has its oldest on top, so its top is the front of the queue. If the outbox is empty, the front is at the bottom of the inbox, and moving the inbox brings it to the top.

The rule breaks if we move values too early. The version below moves the inbox on every `pop`. Watch the second `pop`: 6 lands on top of 3, which arrived earlier, and leaves first.

<figure data-figure="refill-trap"></figure>

There are two more traps:

- `empty` must check both stacks. Push 6 and 8, then pop once. The inbox is empty, but 8 is waiting in the outbox.
- `peek` must read the outbox, never the top of the inbox. Push 1 and 9, then peek. The answer is 1, not 9.

### Cost

One `pop` can move many values, so a single call can take O(n) time. But each value moves from the inbox to the outbox at most once in its life. It is pushed at most twice and popped at most twice.

So any run of `n` calls takes O(n) time in total. That is O(1) per call on average over the run, which is called amortized O(1). The two stacks hold each value once, so the space is O(n).
