## Walk from each node

One path is easy: look at its values and find the first prime that divides none of them. The hard part is the number of paths. Every node has a path to every other, and the sum for each start covers the whole tree.

The simplest way is one walk per start. Go outward, and carry the set of primes that divide something so far. The next node can only add primes to that set. At each node we reach, add the smallest prime missing from it.

The picture below does this for the first example. Each step fills one row, and its sentence works out one path in that row.

<figure data-figure="every-start"></figure>

Each walk visits all `n` nodes, and there are `n` walks, so the time is O(n²). For 100,000 nodes that is 10 billion visits. The space is O(n).

The waste is that neighbouring starts share almost all of each path, and every walk begins from nothing.

## Count covered sets, then pass them across each edge

Values stop at 10, so only 2, 3, 5 and 7 can ever divide one. Say a path **covers** a prime when the prime divides one of its values. Four primes make only 16 sets, and a path's MEX-P depends on its set alone. So a node doesn't need its paths. It needs 16 counts: how many of its paths cover each set.

Those counts are easy to move. Put a node in front of a path, and the path's set gains that node's primes. Every path with the same set changes in the same way, so a whole count moves at once.

In code, a set is a number from 0 to 15, with one bit for each prime. Such a number is called a **bitmask**, and `s | cover[u]` adds node `u`'s primes to set `s`.

### First pass: from the bottom up

A path that goes down from a node is either the node itself, or the node put in front of a path from one of its children. So work out the children first. The pictures show only the six sets that occur here.

In the picture below, watch the last step. Two different sets become the same one, and their counts add up.

<figure data-figure="count-down"></figure>

### Second pass: from the top down

The first pass finishes the root only. From any other node `c`, the paths to nodes outside its branch all start by climbing to its parent `p`. From `p`, those nodes are of three kinds:

- `p` itself
- the nodes in the branches of `p`'s other children: take those children's counts from the first pass, and put `p` in front
- the nodes outside `p`'s own branch, which this pass counted one step earlier

Add the three, put `c` in front, and `c`'s row is done.

<figure data-figure="count-outside"></figure>

Passing answers from a parent to its children like this is called **rerooting**.

### Add up

Now add each node's two rows, and multiply each count by the prime its set leaves out.

<figure data-figure="add-up"></figure>

### Why it's correct

Every node `v` is either in `u`'s branch or outside it, so each path from `u` is counted exactly once. Its set is right because every node on the path is put in front once, and each adds its own primes. A set that covers all four primes leaves out 11, the next prime.

### Two near misses

Stopping after the first pass misses every path that climbs. On `upward-pair` it returns 2 for node 1, and the answer is 7.

Going through the nodes in number order is the other. A parent can have a larger number than its child, so its counts may not be ready. On `unsorted-parents` that gives node 0 a sum of 22, and the answer is 29. Our code first walks outward from the root to get an order with parents before children. It uses a list and no recursion, so a line of 100,000 nodes can't run out of stack.

### Cost

Each edge moves 16 counts a fixed number of times, so the time is O(n). Each node keeps two rows of 16 counts, which is O(n) space.
