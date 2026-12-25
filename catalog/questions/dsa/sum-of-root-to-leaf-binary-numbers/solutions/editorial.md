## Carry the number down the tree

A path's number is finished only at its leaf. By then we have passed the nodes above it, and a node has no link back up.

We could copy the list of bits down to every leaf and convert it there. That works. But each copy is as long as the path, so with `n` nodes and height `h` it takes O(n × h) time. Can a node hand down something smaller than the list?

### What one more bit does

Take a binary number and write one more bit at the end. Every old bit moves one place left, where it is worth twice as much. So the old number doubles, and then the new bit is added.

The picture below reads the path 1, 0, 1 one node at a time. Watch the old bits move left.

<figure data-figure="new-bit"></figure>

So a node's number needs only two things: its parent's number and its own bit. The bits behind the parent's number are never read again.

### The walk

Start at the root with the number 0. At each node, the number becomes `so_far * 2 + node.val`. Then there are three cases:

- **A leaf:** the path ends here, so hand back its number.
- **A node with children:** give each child this number, and hand back the sum of what the two sides return.
- **A missing child:** no path goes that way, so hand back 0.

The picture below runs this on the first example. The numbers fill in on the way down. The sums fill in on the way back up.

<figure data-figure="carry"></figure>

Going to the bottom of one branch before starting the next is called depth-first search.

### Why it's correct

The root's number is its own bit, which is right. If a parent's number is right, its child's is too, because the child writes one bit at the end. So every node's number is right, all the way down.

Each leaf hands back its number once, and no other node adds a number of its own. So the root's sum counts every path exactly once.

### Traps

**Reading the bits upside down.** It is tempting to make each level worth twice the one above, since the depth is easy to count. That makes the root's bit worth the least. The picture below tries it on the test `balanced-mix`.

<figure data-figure="upside-down"></figure>

A path that reads the same both ways hides this mistake, so test one that doesn't.

**Taking a node with one child for a leaf.** In the first example, the root's right child has only a right child. Its path goes on, so its 2 must not be counted. Check that both children are missing.

**Stopping at the first leaf.** On `all-ones-fork`, a root with two children, that returns 3. The answer is 6.

### Cost

Each node takes one doubling and one addition. Each missing child takes one check, and there are `n + 1` of them. So the time is O(n).

The calls still open are the nodes between the root and where we are. That is O(h) space. A tree of 1000 nodes in a single chain means about 1000 nested calls, which can pass Python's default limit. There, keep your own stack of nodes, each with its number.
