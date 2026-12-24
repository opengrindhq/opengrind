## Queue, one depth at a time

A tree links each node to its children, but nothing links the nodes that share a depth. In the first example, 2 and 3 sit side by side at depth 2 under different parents. No link leads from one to the other.

We could walk the whole tree once for each depth and keep only the values there. That is correct but slow. With 1000 depths and 10,000 nodes, it looks at nodes about 10 million times.

Every node below the root is a child of a node one depth up. So one depth, read left to right, hands us the whole next depth, already in order.

Keep the nodes still to read in a line called `pending`. Take from the front, and add each node's children at the back. A line like this, where the first in is the first out, is called a queue.

One problem is left. While we read a depth, its children join the same line. Where does the depth end? Count before taking anything. At that moment every node in the line is at the same depth, so `size` is exactly how many to take.

The picture below runs this on the first example. Watch the line change colour. Blue nodes belong to the depth being read, and orange ones are the children behind them. When `size` nodes are taken, only orange is left.

<figure data-figure="count-then-take"></figure>

Reading a tree one depth at a time like this is called breadth-first search, or BFS.

### Why it's correct

At the start, the line holds the root, which is all of depth 0. Now suppose it holds one whole depth, left to right. We take exactly those nodes, and each adds its children in order. What is left is every child of that depth, left to right, which is the whole next depth. So each node lands in one group, at the right place.

### Three ways to get it wrong

**Using a stack.** A stack gives back the node added last. The picture below runs that version on the same tree. Each value reaches the right group, but every group below the root fills from right to left.

<figure data-figure="stack-order"></figure>

**Treating it as a binary tree.** Code that adds only two children for each node loses the third. On a root 1 with children 3, 2 and 4, the 4 never appears.

**Skipping the count.** Code that takes nodes until the line is empty never sees where a depth ends. Everything lands in one group.

### Cost

Each node joins the line once and leaves it once, so the time is O(n).

The line holds at most what is left of one depth and the children added so far. A root with 9,999 children puts them all in the line at once, so the space is O(n) in the worst case. There is no recursion, so a deep tree is safe.

The JavaScript code gives each depth its own array instead of a count, because taking from the front of an array can be slow. The depth ends when its array does.
