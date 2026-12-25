## Take each level as a batch

Averaging a level is easy once you have its nodes. The hard part is getting them. The tree links each parent to its children, but nothing links two nodes on the same level.

The simplest plan starts again from the root for every level and keeps only the nodes at that depth. It is correct, but it passes the top nodes again and again. A chain of 10,000 nodes has 10,000 levels, so that is about 50 million node visits. The time is O(n²) in the worst case.

But every node on a level is a child of a node on the level above. So while we add up one level, we can collect the whole next level.

### Where one level ends

Keep the waiting nodes in a queue, a line where we take from the front and add at the back. Take a node, add its value to the total, and put its children at the back.

Soon the queue holds nodes from two levels, so we need to know where one ends. The trick is to count first. When a level starts, the queue holds that level and nothing else. Its length then is `size`, the number of nodes to take.

The picture below takes one node at a time. Watch the arrow under the queue: it marks where the next level starts. When node 3 is taken, nodes 5 and 10 are still on its level, but 8 and 14 already wait behind them.

<figure data-figure="one-node"></figure>

Walking a tree one level at a time like this is called breadth-first search, or BFS. The JavaScript code keeps the children in a second list, which draws the same line between levels.

### One division for each level

The count has a second use: it is what the total is divided by. The picture below runs the same tree, one whole level per step.

<figure data-figure="level-averages"></figure>

It is tempting to skip the count and average each new value with the average so far. The next picture shows where that breaks. Watch the level with three nodes.

<figure data-figure="pair-fold"></figure>

So keep the total and divide once, when the level is complete.

### Why it's correct

The root is alone on its level. After that, each level queues all its children, and those are exactly the next level. So every node is added once, to the total of its own level, and `size` counts exactly those nodes.

The total needs a wide type. Two values of 2,147,483,647 already add up to more than a 32-bit integer can hold. In C++ and Java the total would wrap around to -2, and the average would be -1. The code there keeps the total in a `double`. The largest possible total is about 21 trillion, which a `double` holds exactly.

### Cost

Each node joins the queue once and leaves it once, so the time is O(n).

The extra space is the waiting nodes. They come from at most two neighbouring levels, so it is O(w), where `w` is the number of nodes on the widest level. In a full tree the last level holds about half the nodes, so in the worst case that is O(n).

A depth-first walk also works. It keeps one total and one count for each depth, and divides at the end. It is O(n) time too, but its extra space follows the height of the tree.
