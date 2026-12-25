## Scan forward from each node

The larger value may sit in the very next node, or far down the list, or nowhere. From one node alone we can't tell how far to look.

The simplest way is to go and look. For each node, check the nodes after it in order. Stop at the first strictly larger value and write it down. If the list ends first, the answer stays 0.

A linked list has no positions to jump to, so we first copy its values into an array. Then node `i` is simply `values[i]`.

The picture below does this on the fourth example. Its grid has a cell for every pair of nodes, and each step fills one row.

<figure data-figure="scan-each-node"></figure>

This is correct, because it stops at the first larger value and misses none before it. But look at column 4 of the grid. Nodes 1, 2 and 3 all walk forward and find the same 6, each on its own.

On a list that never rises, every node looks all the way to the end. For 10,000 nodes that is about 50 million looks. So this is O(n²) time. The array and the answers take O(n) space.

## Keep waiting positions on a stack

Turn the question round. Don't ask each node to look forward. Let each new node answer the earlier ones that are still waiting.

Which ones does it answer? **If a node is still waiting, no value after it so far was larger. So the waiting values never rise from oldest to newest, and the newest is always the smallest.**

So a new value checks the newest waiting node first. If that one is smaller, it has its answer, and we check the next. If it isn't smaller, no older one is either, and we stop. Then the new node starts to wait too.

We only add and remove at the newest end, so the waiting nodes are a stack. Its values never rise from bottom to top, so it is called a monotonic stack. We store positions, because a position tells us both where to write the answer and which value is waiting.

In the picture below, watch the stack: its values never rise as it grows. Then watch the 6 answer three nodes and stop at the 8.

<figure data-figure="waiting-nodes"></figure>

### Why nothing is missed

A node comes off the stack at the first larger value. Any earlier one would have taken it off already. A node left at the end never met a larger value, so its 0 is right.

The last picture runs the same code beside the grid of pairs. A pair is crossed out for one of two reasons. Its row's node already has an answer, or a waiting node nearer the top was not smaller than the new value.

<figure data-figure="skipped-pairs"></figure>

The near-miss is taking off equal values, with `<=` in place of `<`. On `[2, 2, 3]` the second 2 then answers the first, and the result starts with 2. The right answer is `[3, 3, 0]`.

### Cost

One node may take many others off, so the loop inside a loop looks slow. But each node goes on the stack once and comes off at most once. Each node also makes at most one check that finds nothing. So the whole run is O(n) time.

The array and the answers take O(n) space. The stack can too: if the list never rises, every node stays on it.
