## Compare each node with everything below it

The two nodes of the best pair can be many levels apart, so looking at neighbours is not enough.

It is tempting to do just that: measure each node against its parent and keep the widest gap. The picture below tries it on the fourth example. Watch the last step.

<figure data-figure="parent-only"></figure>

The shortcut returns 9. But 3 is also above 14, two levels up, and that gap is 11.

So measure every pair. Take each node in turn, and walk through everything below it. Every ancestor pair is a node and one node below it, so no pair is missed.

<figure data-figure="every-pair"></figure>

The same nodes are visited again and again: 14 is measured against 6, 3 and 8. A node is visited once for each node above it, so the time is O(n × depth). On a single chain of 5,000 nodes that is about 12.5 million pairs, or O(n²). That still finishes here, but it grows fast.

The space is O(depth), for the nodes waiting to be visited.

## Walk down carrying the smallest and largest value so far

Turn the question round: stand on a node and look up. Which value above it is furthest away?

Put the values above it on a number line. They fill a stretch from the smallest to the largest. Whichever way you look from the node, the furthest point of that stretch is one of its two ends. So a node only needs two numbers: the smallest and the largest value above it.

Those two numbers are easy to keep up to date. What is above a child is what was above its parent, plus the parent itself. So the parent's value may replace the smallest, the largest, or neither.

Walk the tree from the root, handing each child its two numbers. A stack holds the nodes still waiting. In the picture below, watch the orange bar, which is the stretch of values above the blue node.

<figure data-figure="carry"></figure>

The 14 never meets the 6. It is handed only 3 and 8, and 3, the far end, gives the gap of 11.

This is a depth-first search that carries a running minimum and maximum.

### Why it's correct

Every node's two numbers come from nodes on its own path, so each gap measured is a real ancestor pair. And no other ancestor can be further away, because its value lies between the two ends. So the widest gap of every node is measured, and the largest of those is the answer.

Two slips break this:

- **Using the smallest and largest of the whole tree.** They may sit in different branches. On `global-range-trap`, `[50, 0, 100]`, that returns 100. The answer is 50.
- **Checking only one end.** With the largest alone, `short-chain`, `[1, null, 2, null, 3, null, 4, null, 5]`, returns 0, since every node is larger than all those above it. The answer is 4.

The root has nothing above it. Giving it its own value for both numbers makes its gap 0, which can never win over a real pair.

### Cost

Each node goes on the stack once and comes off once, with a few comparisons, so the time is O(n).

The stack holds at most about one waiting node for each level, so the space is O(depth). That can reach O(n), when the tree is one long side with a leaf hanging off each node.
