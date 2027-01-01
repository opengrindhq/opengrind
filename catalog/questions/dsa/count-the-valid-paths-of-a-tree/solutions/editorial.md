## Walk every path

There is exactly one path between any two nodes of a tree. The hard part is how many pairs there are, and that a path can be long.

First, find the primes. The sieve of Eratosthenes starts with every number from 2 to `n` marked prime, then crosses off the multiples of each prime it meets.

Now walk the tree from every node. Going one edge further adds one node to the path, so the count of primes grows by one when that node is prime. When the walk ends, we know the count for every other node. Each end with a count of exactly one gives a valid path.

Every path would show up twice, once from each end. So from start `a` we only count ends with a larger label.

The picture below walks the second example, one start at a time.

<figure data-figure="every-walk"></figure>

It is correct, because every pair is looked at once. But there are `n` walks over `n` nodes. That is O(n²) time and O(n) space. For 100,000 nodes it is 10 billion node visits, which is too slow.

## Group the non-prime nodes, then join through each prime

The walks repeat work. Take the fourth example, with the edges 2-1, 2-6, 1-4, 1-3, 3-7 and 6-5. Nodes 1 and 4 are neighbours and neither is prime. A path from either one to a node elsewhere meets the same primes. We can count them together.

So cut out every prime. The other nodes fall into pieces, and no path inside a piece holds a prime. To find a piece, start at a node without one and spread along the edges, stopping at every prime. This is a depth-first search, and the pieces are the connected components of the non-prime nodes.

The picture below finds the pieces of the fourth example and counts their nodes.

<figure data-figure="cut-pieces"></figure>

Now put one prime `p` back. A valid path through `p` holds no other prime, so each of its ends is either `p` itself or a node in a piece touching `p`.

Take the pieces touching `p` one at a time. Every node in the new piece has the same partners: `p`, and every node in the earlier pieces of `p`. So the piece adds `size × (1 + before)` paths, where `size` is the number of nodes in the piece and `before` counts the nodes in the earlier ones.

Watch the `partners` column below. It starts at 1 for each prime and grows when a second piece joins.

<figure data-figure="join-pieces"></figure>

### Why nothing is missed or counted twice

A valid path has exactly one prime, so it is counted at that prime and no other. Two pieces touching `p` can't also be joined some other way, because a tree has no cycles. So a path between them must cross `p`, and crosses no other prime. Within one prime, a pair is counted only when the later of its two pieces arrives.

The prime can be an end too. Dropping the 1 from `1 + before` loses those paths. On the first example that mistake returns 1, but the answer is 5.

### Cost

The sieve takes O(n log log n) time, which is very close to linear. Finding the pieces visits each node once and each edge twice. The joining step looks only at the edges of primes. So the sieve decides the total: O(n log log n) time. The primes, the edges and the pieces take O(n) space.

The answer can pass what a 32-bit integer holds. In a star with a prime in the middle, every pair of non-prime nodes is a valid path. So keep the total in a 64-bit integer.
