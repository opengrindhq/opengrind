## Walk one level at a time

Adding up a level is easy once you have its nodes. The hard part is getting them. The tree links each parent to its children, but nothing links two nodes on the same level.

The simplest plan starts again from the root for every level. To add up level 3, walk down from the root and keep only the nodes on level 3. Then start over for level 4. It is correct, but it passes the top nodes again and again. A chain of 10,000 nodes has 10,000 levels, so that is about 50 million node visits. The time is O(n²) in the worst case.

But every node on level 4 is a child of a node on level 3. So while we add up one level, we can collect the whole next level.

### Where one level ends

Keep the waiting nodes in a queue, a line where we take from the front and add at the back. Take a node, add its value to the total, and put its children at the back.

Soon the queue holds nodes from two levels, so we need to know where one ends. The trick is to count first. When a level starts, the queue holds that level and nothing else. Its length then is `size`, the number of nodes to take. Children that join meanwhile wait behind them for the next round. The JavaScript code keeps the children in a second list, which draws the same line.

The picture below takes one node at a time from a small tree. Watch the arrow under the queue: it marks where the next level starts. When node 9 is taken, node -1 is still on level 2, but 4 and 7 already wait behind it.

<figure data-figure="one-node"></figure>

Walking a tree one level at a time like this is called breadth-first search, or BFS.

### Which level to keep

Two things are enough to remember: the best total so far and its level. When a level is finished, compare its total with the best. Replace the best only when the new total is strictly larger.

The picture below runs the same tree, one whole level per step. Watch level 3, whose total equals the best.

<figure data-figure="level-sums"></figure>

### Why it's correct

The root is alone on level 1. After that, each level queues all its children, and those are exactly the next level. So every node is added once, to the total of its own level.

Levels are met from the smallest number up. A strict comparison therefore keeps the smallest level among equal totals. Using `>=` lets a later level take over: on the tree `[2, 1, 1]` it returns 2, but the answer is 1.

The best total must not start at 0. Every value can be negative, and then no level ever beats 0. The picture below shows it on a tree of two nodes.

<figure data-figure="zero-start"></figure>

So let the first level be the best with no comparison, as the solution does.

### Cost

Each node joins the queue once and leaves it once, so the time is O(n).

The extra space is the waiting nodes. They come from at most two neighbouring levels, so it is O(w), where `w` is the number of nodes on the widest level. In a full tree the last level holds about half the nodes, so in the worst case that is O(n).
