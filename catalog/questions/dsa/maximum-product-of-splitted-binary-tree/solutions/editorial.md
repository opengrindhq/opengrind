## Walk the piece below every edge

Any edge can be the best one, and the two sums change with every choice. Nothing in the shape of the tree says where to cut.

So try them all. Cutting the edge above a node splits off that node with everything below it. Call the sum of that part the piece. If the whole tree adds up to `whole`, the other part must add up to `whole - piece`. The product for this cut is `piece * (whole - piece)`.

First add up the whole tree. Then, for each edge, walk the piece below it and add up its values. The picture below does this on the last example. Watch which nodes turn blue more than once.

<figure data-figure="each-cut"></figure>

Every edge is tried, so the answer is right. But a node is read again for each cut above it. In a line of 50,000 nodes that makes about 1.25 billion reads. The time is O(n²). The nodes waiting to be visited take O(n) space.

## Total every subtree in one bottom-up pass

A node's piece is its own value plus the pieces of its children. So once the children are finished, one short sum finishes the parent, and no walk is needed.

We only have to finish every child before its parent. List the nodes level by level, so each parent stands before its children. Then go backwards through the list, adding each node's total into its parent's.

The picture below shows the tree above its list. Watch the 1: both its children are added in before its own turn comes.

<figure data-figure="add-up"></figure>

One pass gives the piece for every cut, and the root ends up with the sum of the whole tree. Working from the leaves up like this is a post-order computation.

Now each cut takes one subtraction and one multiplication. The root is left out, because it has no edge above it.

<figure data-figure="score-cuts"></figure>

### Why it's correct

Each edge has exactly one node just below it, so going through every node but the root tries every cut once. Going backwards, a node's children come before it, so its total is complete when it is used.

The best cut can be deep in the tree. Here the edges at the root give 133 and 153, but the cut above the 10 gives 160.

### The remainder comes last

A remainder doesn't keep the order of the products. A product past the modulus can have a much smaller remainder. The third example shows it: a version that compares remainders returns 600,000,000, but the answer is 199,999,993.

<figure data-figure="remainder-too-soon"></figure>

So compare the exact products, and take the remainder of the winner. The sums reach 500 million, so a product can reach about 6 × 10^16. That fits in a 64-bit integer. It doesn't fit in 32 bits, and it is past what a JavaScript number holds exactly, so the JavaScript code uses `BigInt`.

### Cost

Each node is listed once, added into its parent once and scored once, so the time is O(n). The list, the parents and the totals take O(n) space. There is no recursion, so a line of 50,000 nodes can't overflow the call stack.
