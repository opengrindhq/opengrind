## Tree DP on the number of halvings above

The second way changes the coins in every node below. So the best choice at a node depends on nodes we haven't reached yet.

The simplest plan is to try every mix of choices. It is correct, but each node doubles the number of mixes. A tree with only 41 nodes already has about two trillion.

A quicker idea is to work down from the root and take the way that scores more at each node. The picture below runs it with `k = 6`. Watch node 2 after the root is halved.

<figure data-figure="better-now"></figure>

It ends with 7 points, but 12 are possible. The second way gained 2 points at the root. That halving took much more from the nodes below.

### What a node needs to know

Suppose the nodes above have all made their choices. How do those choices reach a node? The picture below follows node 3 through every mix.

<figure data-figure="only-the-count"></figure>

A node's coins depend on one thing only: how many of the nodes above it took the second way. Call that count `d`. The node then holds `coins[v]` halved `d` times.

There are few counts to care about. Coins are at most 10,000, which is less than 2 to the power 14. After 14 halvings every node is empty, so any larger count behaves like 14. That leaves 15 counts, from 0 to 14.

### One best total for each count

For each node and each `d`, work out the best total for the node and everything below it. With `d` halvings above, there are two choices:

- **First way.** Score the coins left minus `k`. The children also have `d` halvings above them, so add their totals for `d`.
- **Second way.** Score half the coins left. The children now have one more halving above them, so add their totals for `d + 1`.

Keep the larger. Each total needs only the children's totals, so every child must be finished before its parent. Walk down from the root with a stack and list each node as it is taken. That list has parents before children, so read it from its end.

The picture below fills in the totals. Each column is one count of halvings. Watch the purple cells: the second way always reads one column to the right.

<figure data-figure="leaves-up"></figure>

The root has nothing above it, so its total for 0 halvings is the answer: 12.

Storing the best totals for small parts and building larger ones from them is dynamic programming. On a tree it is often called tree DP.

### Why it is correct

Once `d` is fixed, the parts below two different children share no nodes and don't affect each other. So their best totals simply add up. The two ways cover every choice at the node, and we compare both in full, with everything below included.

Three slips are easy to make:

- **Halving only the node itself.** If the second way reads the children's totals for `d` instead of `d + 1`, `parent-greedy-trap` returns 7 instead of 6.
- **Keeping too few counts.** With 5 counts instead of 15, `example-4` still passes, but `random-tree` returns too much. Its larger coins survive more than 4 halvings, and the code stops halving them.
- **Taking the nodes in number order.** A parent can have a larger number than its child. Going from the last number to the first, `mixed-small` returns 28 instead of 34.

### Cost

Each node does constant work for each of 15 counts, so the time is O(n). The neighbour lists and the totals take O(n) space.

The tree can also be one chain of 100,000 nodes. A recursive walk could overflow the call stack there, and the list avoids that.
