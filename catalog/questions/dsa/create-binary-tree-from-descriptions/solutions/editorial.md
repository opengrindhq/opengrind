## Scan the built nodes for each parent

Each description gives one link. Adding a link is easy once we hold both nodes. But the lines come in any order, so a value may have a node already, made many lines ago. We have to find it.

The simplest way is to keep every node in a list. To find a value, read the list from the front. If no node has that value, make one and add it at the end. Then set the left or right link that the description names.

The picture below runs the searches for the fourth example. Watch the rows get longer as the list grows.

<figure data-figure="scan"></figure>

After the last description, one node is left without a parent. That is the root. Each child's value was kept in a second list, so look for the node whose value isn't there.

This is correct but slow. One search can read every node built so far. With 10,000 descriptions that is up to about 100 million reads: O(n²) time. The nodes and the list of children take O(n) space.

## Map from value to node, and the root by elimination

Why search at all? It is tempting to make a new node for each child and move on. The picture below tries that on the same example. Watch 7 when the third line is read.

<figure data-figure="second-copy"></figure>

The values are unique, so a value must always mean the same node. The link from 2 to 7 was made on one node, and the root got another one. The `root-listed-last` test catches this too.

So we need the search's answer without the search. Keep a hash map: it stores each value with its node, and finds the node in one step on average. A value gets a node the first time it appears. Every later line gets that same node back.

The root comes almost free. Every node except the root is somebody's child, so its value is in the child column of some line. Cross out each child as its line is read. The one value never crossed out is the root.

The picture below runs both ideas together. Watch the separate pieces join, and the crosses spread along the row of values.

<figure data-figure="one-node"></figure>

In code, the crosses are a set of values, `has_parent`. After the last line, go through the map and return the node whose value isn't in the set.

### Why it is correct

Each line sets exactly one link, between the only nodes that hold those two values. So a piece built early is kept whole when its top node gets a parent. The order of the lines doesn't matter.

The descriptions make one valid tree. In a tree only the root has no parent, so exactly one value is left.

### Two mistakes to avoid

The first line's parent is not always the root. In the example it is 2, which is a child of 6. The `root-listed-last` test catches this.

An `is_left` of 1 means the left side. Swapping the sides returns the tree's mirror image, and the `swapped-sides-trap` test catches it.

### Cost

Let n be the number of descriptions. Each one takes two map lookups, one link and one addition to the set. A tree with n links has n + 1 nodes, so finding the root checks at most n + 1 values. The total is O(n) time on average. The map, the set and the nodes take O(n) space.
