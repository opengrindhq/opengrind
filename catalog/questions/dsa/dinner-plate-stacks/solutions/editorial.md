## Scan every stack on each call

A push wants the leftmost stack with room. A pop wants the rightmost stack with plates. Both keep moving, because `pop_at_stack` can take a plate from anywhere in the row.

The simplest answer is to look again each time. A push reads the stacks from the left and stops at the first one with room. When none has room, it adds a new stack. A pop reads from the right and stops at the first one with plates.

The picture below runs the fourth example. Watch the blue counts: the call read them and moved on.

<figure data-figure="scan"></figure>

It is correct, because it follows the rules word for word. But one call can read every stack, so it takes O(s) time for `s` stacks. With capacity 1, each push starts a new stack after reading all the others. That makes about 20 billion reads for 200,000 pushes. Space is O(p + s) for `p` plates, since empty stacks stay in the row.

## Two heaps of stack indices

It is tempting to remember just one place, such as the last stack, and pop from there. The picture below tries that with capacity 2: push 10, 20 and 30, take 30 back with `pop_at_stack(1)`, then pop.

<figure data-figure="last-only"></figure>

When the last stack is empty, another stack must take over. So we have to remember every stack that could be next, with the best one ready. A heap does that. It keeps its smallest item in front, or its largest. Adding an item or removing the front one takes O(log size) time.

Keep two heaps of stack numbers:

- `room` is a min-heap, smallest in front, for stacks that may have room.
- `plates` is a max-heap, largest in front, for stacks that may hold plates.

A stack's number can go out of date. Stack 0 may be listed under `room` and then fill up. **So check the front before using it: if that stack is full, drop the number and look at the next one.** An old number behind the front does no harm, so it can wait. This is called lazy deletion.

The picture below shows each of these checks for the pushes of the fourth example. For 70, it drops stack 0 and goes straight to stack 2. It never reads stack 1, which is full and not listed.

<figure data-figure="find-room"></figure>

A pop does the same with the other heap. If the front stack is empty, drop its number. The next picture picks up after the last push.

<figure data-figure="find-plates"></figure>

If every number is dropped, no stack holds plates and the pop returns -1.

Numbers must also come back. Taking a plate makes room, so the stack joins `room` again. Putting a plate down lists the stack under `plates`. Here is the whole test, one call at a time.

<figure data-figure="whole-test"></figure>

### Why it's correct

A stack gains room only when it is new or loses a plate, and both add its number to `room`. We drop a number only when that stack is full. So every stack with room is always listed. When the front stack has room, no stack to its left does.

The same holds for `plates`, from the other end. A number listed twice changes nothing, because each entry is checked when it reaches the front.

Forgetting to list a stack again breaks this. In the fourth example, 60 would skip the space on stack 0 and land on stack 2.

### Cost

Let `c` be the number of calls. Each call adds at most two numbers, in O(log c) time.

One call may drop many numbers. But each number added is dropped at most once, so all the calls together drop at most `2c`. That makes a call O(log c) amortized, meaning averaged over all the calls.

Space is O(c), for the plates, the stacks and the numbers not yet dropped.
