## One sorted linked list

A linked list keeps values in order without shifting anything. But it has no way to reach the middle.

Start with that list. The first node is the head, which holds -1. That is below every value, so every walk can start there.

All three calls walk the same way: move on while the next value is below the given number. The node after the walk is the only place that number can be. `search` checks that node, `add` links a new node in front of it, and `erase` takes it out.

The picture below runs both searches of the first example. Watch how many values each one passes.

<figure data-figure="one-list"></figure>

Each copy is a node of its own, so duplicates need no special case. But a call may pass every value. That is O(n) time per call, and O(n) space. With 20,000 values stored, one search can take 20,000 moves.

## Skip list with random heights

What if some nodes also held a link that reached further? A walk could take that link whenever it stays below the target. Every value it jumps over is then too small to be the target.

So keep several sorted lists. The bottom one holds every value. Each list above holds only some of the values on the list below it. A search starts at the head, on the top list. It moves while the next value is below the target, then drops down one list and goes on from the same node.

The picture below runs the same two searches. The values marked "skipped" are the ones the walk never reads.

<figure data-figure="walk"></figure>

This is a skip list. Now we need a rule for who joins the higher lists. Links with perfect gaps would need rebuilding after every change.

A coin does it with no rebuilding. Each new node starts with height 1. It gains one for every heads before the first tails, up to 16, the most this code allows. A node of height 3 joins the lowest 3 lists. About half the nodes on a list reach the next one up.

The picture below runs every call of the example. `add` notes the last node it stood on in each list, and links the new node in after those. `erase` does the same walk, then takes the node out of every list it is on.

<figure data-figure="every-call"></figure>

### Why it is correct

Each new node goes right after the last smaller value on each of its lists, so every list stays sorted. The walk only moves to values below the target. It ends on the bottom list, just before the first value that is not below it. If the target is stored, it is that value.

`erase` must compare that value before it removes anything. With no next node, or a next node holding another value, it returns false and changes nothing.

Keeping the values in a set looks simpler, but it loses copies. In `duplicate-trap`, 4 is added twice and erased once, and a set then says it is gone.

### Cost

The lists halve in size on average, so about log n of them hold any values. A walk makes about two moves on each. That is O(log n) time per call on average. Unlucky flips could make a walk long, but with many values that is very unlikely.

A node has two links on average, so the space is O(n).
