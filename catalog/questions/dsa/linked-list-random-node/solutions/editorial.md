## Walk the list on every call

Drawing a fair random number is easy. The hard part is that a linked list has no positions to draw from. It doesn't know its length, and you can only follow one link at a time.

So walk it twice. The first walk counts the nodes. Then draw a position from 0 to the count minus one, and walk that many links from the head. The picture below shows one call on `[31, 58, 12, 74]`. Watch how much of it is walking.

<figure data-figure="count-walk"></figure>

It is fair, because every position is equally likely and each position is one node.

### Cost

Each call takes O(n) time and O(1) extra space. With 10,000 nodes and 10,000 calls, the counting walks alone read 100 million nodes.

## Keep one answer during a single walk

The first walk only finds the length. We can do without it by keeping one answer as we go, and letting each new node try to take it over.

How often should a new node win? The second node should win one time in two, the third one time in three. In general, node number `m` takes the answer with chance 1 in `m`.

The picture below shows why that is fair. It follows twelve equally likely walks. Watch where each new node gets its share.

<figure data-figure="shares"></figure>

A new node takes the same part from every earlier one. So they stay equal to each other, and equal to the newcomer. This holds after every node, wherever the list ends.

In code, node `m` draws a random number from 1 to `m`, and a 1 takes the answer. The picture below runs one call.

<figure data-figure="one-walk"></figure>

This is called **reservoir sampling**: a fair choice from a stream whose length you don't know yet.

The trap is a fixed chance, such as a coin flip for every node after the first. With three nodes, the last would come back half the time instead of a third.

### Cost

There is one walk now instead of up to two, but each call still takes O(n) time. The extra space is O(1). Use it when the list is too long to copy, or when nodes may be added between calls.

## Copy the values once, pick an index

Here the list never changes, yet every call walks it again. So walk it once, in the constructor, and copy each value into an array. The picture below builds it for the first example.

<figure data-figure="copy"></figure>

An array knows its length and reaches any slot in one step. A call draws one index and returns the value there. The picture below makes three calls.

<figure data-figure="pick"></figure>

This run returns 8, 8 and 4, where the example shows 8, 8 and 15. Both are right, because the draws are random.

### Why it is fair

Every node fills exactly one slot, so a fair draw among the slots is a fair draw among the nodes. Repeated values keep a slot each. In `[0, 0, 0, 1, 0]`, a 0 should come back four times in five. Storing only the different values would break that.

Two slips to avoid:

- **A range that includes the length.** The slots of three values are 0, 1 and 2. A draw of 3 reads past the end, and `three-node-long-run` catches it.
- **A range that starts at 1.** The first node is then never picked. With a single node there is nothing left to draw, as `one-node-many-calls` shows.

### Cost

The constructor reads each node once: O(n) time, and O(n) space for the copy. Each call is one draw and one read, so it takes O(1) time.
