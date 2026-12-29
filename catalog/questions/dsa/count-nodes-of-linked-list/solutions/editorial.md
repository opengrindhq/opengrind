## Copy into an array

A linked list doesn't store its length. We hold only the head, and each node knows just one other node: the next one. So the only way to learn how many there are is to visit them.

An array does know its length. That suggests a first plan: copy the list into an array, then ask the array how long it is.

The picture below does this on the first example. Watch the array gain one entry for each node.

<figure data-figure="copy-out"></figure>

It is correct, because one node makes one entry. Copying `n` nodes takes O(n) time. But the array also takes O(n) space: 100,000 nodes need 100,000 extra entries.

Look at what we used the array for. We never read a value back. We only asked for its length.

## Walk and count

If the length is all we need, we can keep that one number and drop the array. **Start `count` at 0 and add 1 for each node.**

The code keeps a variable `node` on the current node. While `node` is not null, add 1 to `count` and move `node` along its link. When `node` is null, the list has ended.

The picture below runs this on the same list. Watch the last step: the node holding 8 is counted first, and only then does the walk run out of nodes.

<figure data-figure="count-along"></figure>

Visiting every item once, in order, is called a traversal. Most linked list solutions are built on this loop.

### Why it works

After each step, `count` is the number of nodes passed so far. It is true at the start, when we have passed none. Each step passes one node and adds one, so it stays true. When `node` is null, we have passed them all.

No node is skipped, because the link always leads to the very next one. No node is counted twice, because the links only go forward.

### Where near misses go wrong

Each of these mistakes is about where to start or when to stop.

- **Starting at 1.** There seems to be a head to count. On an empty list there is none, and this returns 1 instead of 0.
- **Looping while there is a next node.** The last node has no next node, so it is never counted. A list with one node returns 0. In a loop that starts `count` at 0, the test must ask about `node` itself.
- **Stopping at the value 0.** Zero is an ordinary value. On `0, 0` this returns 0, but the answer is 2. Test the node, not what it holds.

### Cost

Each node is visited once, with one addition and one move, so the time is O(n). We can't do better from the head alone, since a node we haven't reached could always have another after it. Only `count` and `node` are kept, so the space is O(1).
