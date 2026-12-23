## Shift a list

Items join at the back and leave from the front. Every time one leaves, a gap opens at the front. What to do with that gap is the whole question.

The simplest answer is to close it. Keep the items in a list, oldest first. `en_queue` adds to the end if there is room. `de_queue` takes the first item off, and the list moves the others along to fill place 0.

The picture below runs the fourth example, one call per step. Watch the arrows at each `de_queue`.

<figure data-figure="shifting"></figure>

Every answer is right, but each removal moves every item that stays. That is O(k) time per `de_queue`, and O(1) for the other calls. The list takes O(k) space.

## Fixed slots with a head and a count

The items only move so that the front stays at place 0. Let the front be anywhere, and nothing has to move.

So take `k` fixed slots and keep two numbers. `head` is the slot of the front item. `count` is how many items are waiting. The queue is the `count` slots that start at `head`.

Removing an item moves `head` on by one and takes one from `count`. Adding an item writes to the slot just after the last one, which is `head + count`.

After a few calls that slot is past the end of the row. But the slots at the start have been freed, so go around: slot `k` means slot 0 again. The remainder does this in one step: `(head + count) % k`. An array used this way is called a ring buffer, or circular buffer.

The picture below runs the same calls. Watch the second `en_queue(9)`: it lands in the slot that 5 left.

<figure data-figure="fixed-slots"></figure>

The list made five moves on these calls. Here no item ever moves.

### Why it's correct

The waiting items always fill the `count` slots from `head` on, in the order they arrived. An add extends that stretch by one at the back. A removal shortens it by one at the front. When `count` is less than `k`, the slot after the stretch is free, so an add never destroys a waiting item.

The last waiting item is `count - 1` slots after `head`, so `rear` reads slot `(head + count - 1) % k`.

### Why keep a count

A tempting version keeps `head` and `tail`, the next free slot, and no count. The two are on the same slot when the queue is empty. They would be on the same slot again when it is full. To tell the cases apart, that version stops one item early. The picture below shows the test that catches it.

<figure data-figure="wasted-slot"></figure>

`count` removes the doubt: 0 is empty and `k` is full.

It also guards the reads. A removed item stays written in its slot until something replaces it. The next version skips the check in `rear`, and returns an item that has already left.

<figure data-figure="old-value"></figure>

### Cost

Each call does a few sums and touches at most one slot, so every call is O(1) time. The `k` slots are made once, so the space is O(k).
