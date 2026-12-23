## Scan again for a free node

An arrow tells you which of two nodes comes first. It doesn't tell you which node goes first of all, and the numbers don't help: in the fourth example, node 4 points back to node 0.

So ask what stops a node from being placed. Only one thing does: an arrow from a node that isn't placed yet. A node with no such arrow is free, and it can go next.

The simplest way reads the arrows of every unplaced node and marks the nodes they point to. Any node left unmarked is free. Place one, then scan again.

The picture below does this on the fourth example. Watch node 5 in the free column.

<figure data-figure="scans"></figure>

There is always a free node to find. If every unplaced node had an unplaced node pointing to it, you could follow those arrows backwards forever. There are only so many nodes, so you would meet one twice, and that is a cycle. The graph has none.

The order is right, but the work repeats. Node 5 is found free four times before it is placed. On a line of 10,000 nodes there are 10,000 scans, and together they read about 50 million arrows. That is too slow. With `V` nodes and `E` arrows, that is O(V × (V + E)) time. The space is O(V).

## Keep a queue of free nodes

Placing a node changes very little. Only the arrows that leave it stop counting, so only the nodes they point to can become free. A node that was already free stays free, because no new arrow ever appears.

So keep what the scan threw away. For each node, count the arrows into it. When a node is placed, lower the count of every node it points to. A count of zero means the node is free.

The free nodes wait in a queue, a list that is served from the front. The queue needs no list of its own. Free nodes join the end of the answer, and a position called `head` marks the next one to place. Everything before `head` is placed, and everything from `head` on is waiting.

The picture below runs this on the same example. Watch the counts of nodes 2 and 3: each has two arrows coming in.

<figure data-figure="counts-queue"></figure>

This order is called a topological sort, and building it from counts is Kahn's algorithm.

### Why it works

A node joins the row only when its count is zero. By then, every node that points to it has been placed, so it is already earlier in the row. Every arrow points forward.

No node is left out either. While some node is unplaced, one of them has no arrow from another unplaced node. Its count is zero, so it is in the queue.

### The traps

- **Joining too early.** When node 5 is placed, node 2 drops from 2 to 1. Node 0 still points to it. Add a node only when its count reaches zero, not when it drops.
- **Starting with one node.** Nodes 4 and 5 both start at zero. Every such node must go in at the start, because no arrow will ever bring it in later.
- **Trusting the numbers.** Returning `0` to `V - 1` fails on `index-order-trap`, where node 2 points to node 0.

A repeated arrow needs no special care. It is counted twice and lowered twice.

### Cost

Each node is placed once. Each arrow is read twice: once to count it, and once when the node it leaves is placed. That is O(V + E) time. The counts and the answer take O(V) space.
