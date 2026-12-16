## Walk the tree level by level

The depth is the number of levels that hold at least one node. So walk the tree one level at a time, and count the levels.

Keep the nodes of the current level in a list. Each pass counts that level, then builds the next list from the children of its nodes. Missing children are skipped. The walk ends when a level has no nodes.

The picture below steps through the first example, one pass at a time. The first row holds the nodes counted in this pass. The second row holds the nodes found for the next pass. The depth card rises by one with each pass.

<figure data-figure="walk"></figure>

Watch the last pass. Its children are all missing, so the next list is empty, and the walk stops.

Some tempting shortcuts are wrong. Following only the left side misses a deep right side. Stopping at the first leaf misses a deeper leaf elsewhere. Counting every node gives the size of the tree, not its height.

Each node is put in a list once, so the time is O(n). The list holds one level at a time, so the space is O(w), where w is the widest level. The walk is a loop, not a recursion, so a chain of 10,000 nodes does not exceed the call stack.
