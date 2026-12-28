## Keep root distances, fix every node below

Adding up one path is easy. But there can be 100,000 queries, each path can be 100,000 edges long, and the weights keep changing.

So don't store paths. Pick node 0 as the root, and store one number for each node: its distance from the root. Take the ways from `x` and `y` up to the root. They join at some node, called the lowest common ancestor. From there up they are the same, and the path between `x` and `y` uses none of that part. So:

`distance(x, y) = root(x) + root(y) - 2 × root(meeting node)`

Now an edge changes by some amount. Every node below that edge reaches the root through it, so all their root distances move by that same amount. No other root distance moves.

The picture below runs the first example. Watch how many numbers each update has to correct.

<figure data-figure="root-distances"></figure>

It is tempting to correct only the lower end of the edge. On the test `subtree-trap`, the edge from 0 to 1 grows from 1 to 5, and then we ask for the distance from 0 to 2. Node 2 hangs below node 1, so its root distance is out of date. The answer comes out as 2 instead of 6.

Correcting every node below is right, but slow. In one long chain, a single update can touch almost every node, and so can the climb to the meeting node. That is O(n) time for each query, or O(n × q) for `q` queries. The space is O(n).

## Root distances with subtree range updates

**An update adds the same amount to every node below one edge. If those nodes stood side by side in a row, it would be one change to one stretch.**

### Put each branch side by side

Walk the tree depth-first, and number the nodes in the order the walk reaches them. The walk finishes everything below a node before it goes anywhere else. So a node and everything below it get positions with no gap. This order is called an Euler tour.

<figure data-figure="numbering"></figure>

A branch starts at its top node's position, `tin`. It ends at `tout`, which is `tin` plus the number of nodes in the branch, minus 1.

### One update, one stretch

The picture below writes each edge's weight in the column of every node below it. Adding down a column gives that node's root distance. Watch the updates: each one changes a single unbroken stretch.

<figure data-figure="stretches"></figure>

### Change only the two ends

A stretch can still be long, so we don't fill it in. Put the change in at the stretch's first position, and take it out just past its last one. Now add up everything from the left as far as some node. Inside the stretch, that total includes the change. After it, the two cancel. Before it, neither is counted.

We need to change one position, and to add up everything as far as one position. A Fenwick tree does both in O(log n) time. It is a set of stored sums, each covering a few positions side by side. Each position is in at most about log n of them, and at most about log n of them add up to any total from the left.

<figure data-figure="stored-sums"></figure>

Taking the change out matters. Skip that in an update, and every node after the stretch moves too: `star-mix` returns 5 instead of 17.

### Find the meeting node in jumps

The climb must be fast too. The tree's shape never changes, so before the queries we store where each node lands after 1, 2, 4, 8 and more links up. This is called binary lifting.

First bring the deeper node level with the other. If they are now the same node, that is the answer. Otherwise try the jumps from largest to smallest, and jump both only when they land on different nodes. They stop just below the meeting node.

<figure data-figure="meeting"></figure>

### Why it's correct

Every edge's weight is counted for exactly the nodes below it, at the start and after each update. So each total from the left is a true root distance. The part above the meeting node is counted once from each end, so taking it away twice leaves exactly the path.

If `x` and `y` are the same node, they meet at that node, and the sum gives 0.

### Cost

The jumps take O(n log n) time and space to prepare. An update changes two positions, and a query reads three totals and makes at most about 2 log n jump checks. So each costs O(log n), and the whole run takes O((n + q) log n) time.
