## Flip each place in turn

An add touches every place that holds a 1, and a flip can change half the list at once. Both look like a lot of work per query.

The adds are easier than they look. Nobody asks for a single value of `nums2`, only for its sum. An add of `p` gives `p` to each 1, so the sum grows by `p` times the number of 1s. Keep two numbers, the sum and that count, and an add is one multiplication.

That leaves the flips. The simplest way is to walk the range, change each place, and move the count by one each time. The picture below runs this on the fourth example, one query per step. Watch which queries fill in orange cells.

<figure data-figure="walk-the-range"></figure>

It is correct, because the count follows every single change. But a flip can cover the whole list. With 100,000 queries over 100,000 places, that is up to 10 billion writes. The time is O(n × q) for n places and q queries, and the copy of the list takes O(n) space.

## Flip whole stretches in a tree

An add needs only the count, never where the 1s are. So we want a flip to change the count without visiting the places.

For one stretch, that is a subtraction. A flip turns its 0s into 1s and its 1s into 0s. So the new count is the size of the stretch minus the old count.

<figure data-figure="whole-stretch"></figure>

A flip can start and end anywhere, so we need counts for stretches that fit any range. Keep a segment tree: the top node covers the whole list, and the two nodes under each node cover its halves, down to single places. Each node holds how many 1s are in its stretch. Any range is made of a few whole nodes.

So a flip goes down from the top. A node outside the range is left alone. A node wholly inside gets the subtraction, and we stop there. A node partly inside sends the flip to its halves, then adds their counts up.

Stopping early leaves the nodes below out of date. So the node remembers that they still owe a flip. This is called lazy propagation: the work waits until someone needs those nodes. In the picture below, a node that remembers a flip is orange. Watch what happens when the second flip has to go under one.

<figure data-figure="flip-the-tree"></figure>

### Why it's correct

After every query, a node's count is right unless a node above it is orange. Nobody reads a count below an orange node before catching it up. The top node has nothing above it, so its count is always right, and that is the only count an add reads.

Flipping twice changes nothing. So one yes-or-no flag per node is enough, and a second flip on an orange node just clears it.

The step people forget is catching up the halves before going under an orange node. Without it, adding up two stale halves overwrites a correct count. On the fourth example that gives 34, not 25.

Counting the 1s only once, before any query, fails sooner. On `nums1 = [1, 1, 0]`, flipping all three places leaves one 1, but the old count still says two.

### Cost

The tree is about log₂ n levels deep, 17 for 100,000 places. A flip goes under at most two nodes on each level, so it takes O(log n) time. An add and a record take constant time. Building the tree is O(n), so everything takes O(n + q log n) time. The tree takes O(n) space.

The sum can pass 32 bits after a few adds, so keep it, and the product `p` times the count, in a 64-bit integer.
