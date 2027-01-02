## Walk from the root again for every depth

Whether a node is a right leaf depends on two things. It must have no children, which the node itself shows. It must also be a right child, which only its parent knows.

So on the way down, hand each node a flag that says whether it is a right child. The other thing we need is how deep each right leaf sits.

The simplest plan asks about one depth at a time. Walk down from the root and look only at the nodes at depth 0. Then walk again for depth 1, and so on. Each walk goes left to right, and every right leaf at its depth replaces the answer, `best`. Stop at the first depth with no nodes at all.

The picture below runs this on the fourth example. Watch the orange nodes: every walk passes them again to reach the blue ones.

<figure data-figure="walk-per-depth"></figure>

It is correct, because every depth is searched and deeper ones come later. But this small tree has 10 nodes, and the six walks make 39 visits. On a single chain of 100,000 nodes that grows to about 5 billion.

That is O(n × h) time, where `h` is the number of levels. The lists of nodes take O(n) space.

## Walk level by level

When a walk ends, we hold every node at that depth. The next level is made of their children, so there is no need to start from the root again.

Keep the nodes still to read in a line, each with its depth and its flag. Take a node from the front and do two things:

- If it is a right child with no children, it is a right leaf. When its depth is at least `best_depth`, it becomes the answer.
- Add its children to the back of the line, left child first.

Children always wait behind everything already in the line. So a whole level is read, left to right, before the next one starts.

The picture below runs this on the same tree, one node per step. Watch which right leaf is green, and why each one is crossed out.

<figure data-figure="level-walk"></figure>

Reading a tree this way is called breadth-first search, or BFS. The line of waiting nodes is a queue: first in, first out.

### Why it's correct

Depth never drops during the walk. So a right leaf met later is either deeper than `best`, or at the same depth and further right. Both times it should win, whatever its value. In the picture, 7 replaces 8, and then 3 replaces 7.

The same reason makes `>=` the right test. With `>`, a second right leaf at the same depth is turned away, and the leftmost one stays. The picture below shows that version on `[1, 2, 3, null, 4, null, 5]`.

<figure data-figure="leftmost-tie"></figure>

The deepest leaf of the whole tree may be a left child, as 10 is in the fourth example. It must not change the answer, which then stays one or more levels up. And when no right leaf turns up, `best` is still -1, which is what the question asks for.

### Cost

Each node joins the line once and is read once, so the time is O(n).

The line holds parts of at most two neighbouring levels. In a full tree about half the nodes are on the last level, so the space is O(n). There is no recursion, so a chain of 100,000 nodes is safe.
