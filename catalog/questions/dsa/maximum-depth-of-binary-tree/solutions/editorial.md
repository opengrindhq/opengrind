## Walk the tree level by level

The tree can be lopsided, so you can't tell which side is longest without looking at both. Any shortcut that skips a branch can miss the longest chain.

One tempting shortcut follows only left children and counts the nodes on the way. The picture below shows what it sees on the third example.

<figure data-figure="left-only"></figure>

The walk covers only the tinted nodes. It goes from the root to its left child, finds no left child there, and stops. The longest chain carries on through a right child, so the count is too small.

Stopping at the first leaf fails in a similar way. A leaf is a node with no children, and a short branch can reach one early. Counting every node also fails: a full tree of seven nodes has only three levels.

So we have to visit every node, and we need a way to count while we do. A level is the set of nodes at the same distance from the root. A level exists only if some chain reaches that far. So the number of levels is the depth.

We keep a list of the nodes in the current level, starting with the root. Each pass adds one to the count. Then it builds a new list from the children of those nodes, skipping missing ones. When the list is empty, the count is the answer. An empty tree has no root, so we return `0` before the loop starts.

This level-at-a-time walk is called breadth-first search, or BFS. The picture below runs it on the first example. Watch the tint move down one level on each step. The list beside the tree holds the level still to be counted.

<figure data-figure="levels"></figure>

It is correct because the children of one level are exactly the nodes of the next. The first list holds the root, so no level is ever skipped. The loop stops only when there are no nodes left below.

The slip to avoid is adding a missing child to the new list. On a single node, the next list then holds two missing nodes. The code crashes when it reads their children.

**Time** is O(n), because each node enters a list once. **Space** is O(w), where w is the widest level, because we hold only one level and its children.

Many people write this one as recursion instead. The depth of a tree is one plus the deeper of its two sides, and an empty side has depth zero. That is short and also O(n). It keeps one call open for every level of the current branch. On a chain of 10,000 nodes, that can overflow the call stack. The loop above has no such limit.
