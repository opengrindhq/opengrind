## Walk to the back on every push

A queue gives back the oldest value first. So values join at one end and leave at the other. The hard part is reaching both ends quickly.

A linked list keeps each value in a node, with a link to the next node. Say the first node is the front of the queue. The object keeps only `head`, the name for that node.

Then `pop` is easy: give back the value at `head`, and move `head` along one link. But `push` adds at the back, and nothing names the back. It has to start at `head` and follow every link.

The picture below runs the third example, one call per step. Watch the brace grow: it marks the nodes each push walks over.

<figure data-figure="walk-end"></figure>

The answers are right. But with `n` values in the queue, a push takes O(n) time. Pushing 50,000 values takes over a billion steps. A plain array has the opposite trouble: adding at its end is quick, but taking from its front moves every other value along.

## Name both ends

The walk only ever looks for the last node. So don't look for it: remember it. Keep a second name, `tail`, for the node at the back.

- `push` links the new node in behind `tail`, then moves `tail` onto it.
- `pop` still gives back the value at `head`, and moves `head` along one link.

The picture below runs the same calls. Watch which name moves: a push into a queue with values moves only `tail`, and a pop that leaves some moves only `head`.

<figure data-figure="both-ends"></figure>

### Why it's correct

The links from `head` always pass the values from oldest to newest. A push adds the newest value behind all the others. A pop takes the first one, which has waited longest. Neither changes the order of the rest.

The front must be at `head`, not at `tail`. To take a node away at `tail`, we would need the node before it, and no link leads back.

### When the last value leaves

One case touches both names. Pop the only value, and `head` is on no node. `tail` must be cleared too. The picture below shows a version that forgets, on the test `refill-after-empty`.

<figure data-figure="left-behind"></figure>

`push` checks `tail` to see whether the queue is empty. A `tail` left on a popped node gives the wrong answer to that check. The new value is linked in where `head` can't reach it, and the next pop gives -1 where 6 is right.

The fix is one line in `pop`: if `head` is on no node, clear `tail`. The picture below runs the same calls with it.

<figure data-figure="cleared"></figure>

### The order inside a push

Link first, then move `tail`. If `tail` moves first, the old back node is no longer named, so it never gets its link. The new node ends up linked to itself. On the first example, that version gives 9 where 2 is right.

### Cost

Each call reads or changes `head`, `tail` and at most two nodes. That is O(1) time and O(1) extra space, however long the queue is. The queue itself holds one node for each value, which is O(n) space.
