## Walk to the gap and relink

Adding a value to a list is easy to say. In a doubly linked list, every node is reached from two sides, and both sides must agree afterwards.

The simplest way avoids pointers. Copy all the values into an array, put `val` in at index `k`, and build a new list from the array. It works, but to add one node to a list of 10,000, it makes 10,001 new nodes. That is O(n) time and O(n) space.

Almost all of that work changes nothing. The new node goes into one gap, between two neighbours. Every pointer outside that gap is already right. So keep the old nodes and change only the pointers at the gap.

There are four of them:

- the new node's `prev` and `next`;
- the left neighbour's `next`;
- the right neighbour's `prev`.

The picture below sets them on the first example. Watch which two old pointers are replaced.

<figure data-figure="links"></figure>

The code names both neighbours, `before` and `after`, before it changes anything. With both names held, the four pointers can be set in any order. Without `after`, setting `before.next` first would lose the way to the rest of the list.

### The pointer people forget

The right neighbour's `prev` is easy to miss, because the list looks right without it. The picture below leaves it out. Compare the two directions.

<figure data-figure="one-way"></figure>

The test `middle-trap` catches this. To find it yourself, always read the result back from the last node.

### Finding the gap

The left neighbour is at position `k - 1`, so walk `k - 1` moves from the head. The picture below does that for an insert at the very end.

<figure data-figure="walk"></figure>

Stop one node early, not on position `k`. A walk of `k` moves would put the new node one position too late. Here it would run off the end.

At the end of the list, `after` is empty. That is why the code checks it before setting its `prev`.

### Position 0

At the front there is no left neighbour, so this case comes first in the code. It is also the only case where the head changes. The picture below shows what the caller sees from each node we could return.

<figure data-figure="front"></figure>

The test `front-trap` catches a version that returns the old head.

### Why it's correct

The nodes on the left of the gap keep their positions, and the walk stops on the last of them. The new node comes next, so it stands at position `k`. The nodes on its right follow in their old order. Each pair of neighbours at the gap points at each other, and every other pair did already. So both directions agree.

### Cost

The walk takes at most `n - 1` moves for a list of `n` nodes, and setting the pointers takes the same few steps every time. That is O(n) time, the same as copying. What we save is the copying itself: one new node instead of a whole new list, so O(1) space.
