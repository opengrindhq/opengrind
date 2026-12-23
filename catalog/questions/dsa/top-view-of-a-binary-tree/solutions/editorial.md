## Scan the whole level order for each column

A node's column is easy to find: count the left and right steps from the root. The hard part is that nodes from far apart in the tree can land in the same column. Only the highest of them is seen.

So start with a list in the order the rule asks for. Visit the tree one level at a time from the top, each level left to right. For every node, write down its column and its value.

In that list, a higher node always comes before a lower one. On the same level, the node further left comes first. So the first entry in a column is the one you see.

Now take the columns from left to right. For each one, read the list from the start until an entry is in that column. The picture below does this for the fourth example. Watch the grey entries: they are read again for column after column.

<figure data-figure="scan"></figure>

### Cost

With `n` nodes and `w` columns, the time is O(n × w). A straight chain has as many columns as nodes, so 10,000 nodes can take about 50 million reads. The list takes O(n) space.

## One level-order pass, keep the first node per column

The list was already in the right order, so there is no need to go back to it. When the walk visits a node, check its column. If the column is empty, this node is the one you see. If not, a node met earlier hides it.

Keep a map called `seen`, from each column to the first value met there. The walk uses a queue, a line where the first node in is the first out. Each entry holds a node and its column. The root enters with column 0, a left child with `col - 1`, and a right child with `col + 1`.

The picture below runs this on the fourth example. This tree is drawn so that each column lines up from top to bottom. Watch 10 and 60. Both are hidden, but their children still join the queue, and 30 below them reaches a column nobody else does.

<figure data-figure="first-seen"></figure>

This walk is called breadth-first search, or BFS. It finishes one level before it starts the next. At the end, read `seen` in column order.

### Why it's correct

The queue gives nodes level by level, and left to right within a level. So when a node is first in its column, every node still to come is lower, or on the same level and further right. None of them can be seen instead of it. Every node is visited, so no column is missed.

### The order matters

Keeping the first node only works if higher nodes come first. A depth-first walk goes all the way down one side before the other. The picture below keeps the first node in each column too, but walks depth first.

<figure data-figure="left-side-first"></figure>

It reaches 60, three levels below the root, before 70, which is one level below. So it returns `[50, 20, 60, 30]`, and the right answer is `[50, 20, 70, 30]`.

The other near-miss uses the right walk but writes to `seen` at every visit. Then the last node in each column stays, which is the view from below. On `[5, 3, 8, null, 6, 1]` it shows 1 in column 0, not the root 5.

### Cost

Each node enters and leaves the queue once, so the walk is O(n) time. Sorting the `w` columns at the end adds O(w log w). A sorted map does that work during the walk, for O(n log w). Both are within O(n log n).

The columns have no gaps, so you can also track the lowest and highest column and count from one to the other. With a hash map that makes the whole solution O(n) on average.

The queue and the map hold at most `n` entries each, so the space is O(n).
