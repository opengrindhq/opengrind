## Search from every marked node

A node may be next to one marked node and far from another. It counts only if it is close to all of them.

So the nearest marked node tells us little. The picture below counts by it, on a centre with four leaves, two of them marked. Watch the marked leaves: each is 0 from itself, but 2 from the other.

<figure data-figure="near-one"></figure>

What decides is the **worst distance**: how far a node is from its farthest marked node. If that is less than `k`, all the others are too.

The plain approach finds every distance. Run a breadth-first search from each marked node: visit its neighbours, then theirs, and so on, writing down the distances. For each node, keep the largest distance seen.

The picture below does this for three marked nodes. Watch what the last search adds.

<figure data-figure="every-search"></figure>

One search visits all `n` nodes, so `m` marked nodes take O(m × n) time. The space is O(n). With 40,000 marked nodes in a tree of 100,000, that is 4 billion visits, which is too slow.

## Search only from marked nodes that can be farthest

In that picture the third search changed nothing. That was no accident.

Take two marked nodes, a and b, that are as far apart as marked nodes get. From any node, one of these two is a farthest marked node. The picture below shows why a third marked node c can't beat them both.

<figure data-figure="third-one"></figure>

It works because a tree has only one path between two nodes. If the node sits on c's own branch, or its path joins at x itself, c is no better off. The path from x to c is still no longer than the path from x to a or b.

### Finding a and b

Search from any marked node. The farthest marked node it finds is a. Search from a, and the farthest marked node is b. A third search, from b, gives the distances we still miss.

<figure data-figure="find-ends"></figure>

Why is a an end of a farthest pair? Take any farthest pair, and let x be the node on its path nearest to our start. Then a is at least as far from x as both ends are. And from x, a lies in another direction than at least one end. Pair a with that end, and the two are just as far apart.

We can't stop after the first search. In the picture of c above, start from c. Its farthest marked node is b, 4 edges away. Stopping there would take c and b as the pair, but a and b are 5 apart. `many-marked-large` catches that version.

### Counting

Now each node needs only two numbers. The larger is its worst distance. The picture below checks every node, and gives the same worst row as the three searches did.

<figure data-figure="larger-of-two"></figure>

### Cases to check

Comparing with "at most `k`" also counts nodes exactly `k` away. `deep-path-two-marked` catches it: the answer is 10, and that version returns 12.

Only marked nodes can be a or b. Taking the farthest node of all fails on `chain-middle-marked`, where it leaves nothing to count.

With one marked node, a and b are both that node. The code needs no special case.

### Cost

There are three searches, however many nodes are marked. Each visits every node and edge once, so the time is O(n). The neighbour lists and the distances take O(n) space.
