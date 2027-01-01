## Walk each path

A path can cross most of the tree, and a letter on it can change before the next query.

In a tree, only one path joins two nodes. So start at one end and search outward, noting for each node the one it was reached from. Then follow those notes back from the other end, and collect the letters on the way. A set keeps each letter once.

The picture below does this on the second example. Watch how many nodes the two queries share.

<figure data-figure="every-node"></figure>

A change is one write, but a query can read all `n` nodes. That is O(q × n) time for `q` operations, and O(n) space. With 100,000 of each, it is far too slow.

## Chain pieces in a segment tree

We want to read a long path without reading each node. Two ideas do it: make most of the path sit side by side in a line, and keep the letters of whole blocks of that line.

### Cut the tree into chains

Take node 0 as the root. Call the number of nodes in the part of the tree under a node, itself included, its size. Start at the root and always step down to the child with the biggest size. That is one chain. Every child passed by starts a chain of its own, by the same rule.

Number the nodes chain by chain, so each chain fills places next to each other. This is called heavy-light decomposition. Watch the line fill up, one chain at a time.

<figure data-figure="chains"></figure>

### Read a path piece by piece

If the two ends are on different chains, take the end whose chain starts deeper. That is about the top of its chain, not about the node. Read from the top of its chain down to it, which is one stretch of the line. Then move to the parent of that top node. Once both ends are on one chain, one last stretch joins them. The picture below answers both queries of the first example.

<figure data-figure="pieces"></figure>

There are never many pieces. A chain's top was passed by, so its parent has another child at least as big. Going up to that parent at least doubles the size. Each end can do that only about log n times.

### Merge letters with OR

Store a set of letters as a number with one bit for each letter. OR of two such numbers has a bit on when either has it. So a letter in two pieces still counts once. Adding the counts of the pieces is the trap: on `sum-per-segment-trap` it gives 12, but the answer is 9.

Now keep the OR of every block of 1, 2, 4... places, a segment tree. Block `i` is made of blocks `2i` and `2i + 1`. A stretch then needs only a few blocks: at each size, at most one from either end.

<figure data-figure="read-blocks"></figure>

A letter change touches one place. Only the blocks that hold that place can change, so work them out again from the smallest up.

<figure data-figure="one-change"></figure>

The blocks are made again from their halves. Turning bits on in them would be wrong, because the old letter's bit would stay. On `old-letter-gone` that mistake returns 12, and the answer is 9.

### Cost

Cutting the tree and building the blocks is O(n). A change goes up about log n blocks. A query has at most about 2 log n pieces, each read from at most about 2 log n blocks. In total that is O(n + q log² n) time and O(n) space.
