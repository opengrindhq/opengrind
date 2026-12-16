## Walk the tree level by level

The tree can be lopsided, so you can't tell which side is longest without looking at both. Any shortcut that skips a branch can miss the longest chain.

One tempting shortcut follows only left children and counts the nodes on the way. The picture below runs it on the third example. Blue nodes are counted. A crossed-out node is a right child the walk never looks at.

<figure data-figure="left-only"></figure>

It returns 2, but the answer is 3. The longest chain turned right at node 1, where the walk stopped.

Stopping at the first leaf fails in a similar way. A leaf is a node with no children, and a short branch can reach one early. Counting every node also fails: a full tree of seven nodes has only three levels.

So we have to visit every node, and we need a way to count while we do. A level is the set of nodes at the same distance from the root. The picture below sets the levels out in rows, then tints the longest chain.

<figure data-figure="one-per-level"></figure>

A child is always one level below its parent. So a chain takes one node from each level it reaches. The longest chain reaches the lowest level, so the number of levels is the depth.

We keep a list of the nodes in the current level, starting with the root. Each pass adds one to the count. Then it builds a new list from the children of those nodes, skipping missing ones. When the list is empty, the count is the answer. An empty tree has no root, so we return `0` before the loop starts.

This level-at-a-time walk is called breadth-first search, or BFS. The picture below runs it on the same tree. The orange level is in the list, waiting for the next pass. Blue levels are counted, each with its number. Watch the second pass: node 6 has no child, but node 1 does, so the walk goes on.

<figure data-figure="levels"></figure>

It is correct because the children of one level are exactly the nodes of the next. The first list holds the root, so no level is ever skipped. The loop stops only when there are no nodes left below.

The slip to avoid is adding a missing child to the new list. On a single node, the next list then holds two missing nodes. The code crashes when it reads their children.

**Time** is O(n), because each node enters a list once. **Space** is O(w), where w is the widest level, because we hold only one level and its children.

Many people write this one as recursion instead. The depth of a tree is one plus the deeper of its two sides, and an empty side has depth zero. That is short and also O(n). It keeps one call open for every level of the current branch. On a chain of 10,000 nodes, that can overflow the call stack. The loop above has no such limit.
