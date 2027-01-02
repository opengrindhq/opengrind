## Recount for every edge

Finding the largest indegree is only half the job. Several nodes can share it, and then the name decides.

Start with the plain way. An edge adds to the indegree of the node it ends at, so only those nodes can win. For each edge, take its end node and read the whole list again, counting the edges that end there.

Keep the best node so far. A larger indegree replaces it. An equal one replaces it only if its name is smaller.

The picture below runs this on the fourth example. Each row is one full pass over the edges, and the blue cells are the edges that end at that row's node.

<figure data-figure="recount"></figure>

Nothing is missed, because every node that an edge ends at gets a row. But look at the repeated rows: `d`, `b` and `e` are each counted twice. And every row reads all seven edges again.

With `n` edges that is `n` passes of `n` edges, so O(n²) time. For 100,000 edges it is 10 billion checks, which is too slow. The space is O(1).

## Count, then pick the smallest

One look at an edge tells us everything it can add. It raises the indegree of its end node by one, and changes no other node.

So keep a count for every node at the same time, and read the edges once. A hash map holds the counts: it takes a name and finds its count in about constant time.

The picture below reads the same seven edges. Watch the counts: each edge raises exactly one of them.

<figure data-figure="tally"></figure>

Now the edges are finished with. Take the highest count, then look through the counts for the nodes that have it. Among those, keep the smallest name.

<figure data-figure="pick"></figure>

`d` comes first in the counts, but `b` has the same count and a smaller name. So `b` is the answer.

### Why it's correct

Each edge ends at one node and is counted there once. So after the pass, every count is that node's indegree. Copies of an edge and edges from a node to itself need no special case.

There is always at least one edge, so the highest count is at least 1. A node that no edge ends at has indegree 0. It can't win, so leaving it out is safe. In the fourth example that node is `a`, the smallest name of all.

### The trap

It is tempting to keep the winner while counting, and replace it only when a count goes above the best. On a tie, that keeps the node that got there first.

Test `first-to-max-trap` has the edges `p → b`, `q → b`, `r → a`, `s → a`. Both nodes end with 2, but `b` gets there first. The shortcut returns `b`, and the answer is `a`. Settling ties after the counting avoids this.

Compare the names as strings, not by length. In `prefix-names`, the nodes `bb`, `b` and `aa` tie, and `aa` wins although `b` is shorter.

### Cost

Reading the edges takes `n` steps. There are at most `n` counts, so finding the top and picking the name take at most `n` steps each. Names have at most 10 characters, so comparing two is constant work. The total is O(n) time.

The hash map holds one entry for each node that an edge ends at, so the space is O(n).
