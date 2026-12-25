## Collect the values, sort them, compare neighbours

The two closest values can sit far apart in the tree. A node's nearest value may be several levels below it.

So checking only parents and children is not enough. The picture below tries it on the fourth example. Watch the last step: the root and the closest value to it are never compared.

<figure data-figure="links-only"></figure>

It returns 5, but the answer is 1. To be safe, we could compare every node with every other. With `n` nodes that is about n²/2 pairs.

Most of those pairs can't win. Write all the values down and sort them. Now take two values that are not neighbours in the list. Some value lies between them, and it is closer to each of the two than they are to each other. So a closest pair is always two neighbours.

The picture below measures the neighbours one by one. The grid has a cell for every pair. Watch each step cross out the wider pairs above the one it measured.

<figure data-figure="neighbours"></figure>

The sort must come before the comparing. In the order this walk collects them, 19 and 20 are not neighbours, and their gap is missed.

### Cost

Collecting the values takes O(n) time and sorting takes O(n log n), so the total is O(n log n). The list holds every value, which is O(n) space. But the tree already keeps its values in order, and this throws that order away.

## Walk the tree in order

Look at any node. Its left side holds smaller values, and its right side holds larger ones. So read the whole left side first, then the node, then the right side. The values then come out from smallest to largest, with no sort. This is called an in-order walk.

Only neighbours matter, so the walk needs to remember one value: `prev`, the one read just before. At each node, measure the gap to `prev` and keep the smallest gap in `best`. Then `prev` becomes this node's value.

To come back up after a left side, keep a stack of nodes still waiting to be read. Go left as far as you can, putting each node on the stack. Take the top one, read it, and go to its right side.

The picture below runs this on the fourth example. Watch 19 and 20: they are three levels apart in the tree, but one is read right after the other.

<figure data-figure="walk-in-order"></figure>

### Why nothing is missed

The values come out sorted, so `prev` is always the largest value below the current one. Every value read earlier is smaller than `prev`, so its gap is wider. Each pair of neighbours is measured once, and a closest pair is one of them.

The first value read has nothing before it. Starting `prev` at 0 adds a gap that isn't real: on `two-nodes-far` that returns 0, but the answer is 100,000. Leave `prev` empty until one value has been read.

### Cost

Each node goes on the stack once and comes off once, so the time is O(n). The stack only holds nodes on one path down the tree. That is O(h) space, where `h` is the height. On a tree that is a straight line to the left, `h` is `n`.
