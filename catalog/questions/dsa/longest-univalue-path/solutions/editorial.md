## Check every pair of nodes

The longest path can sit anywhere in the tree. It need not touch the root, and it can go up and then down again. So where do we look for it?

A path has two ends. The simplest way is to try every pair of nodes as those ends:

1. Skip the pair if the two values differ.
2. Walk up from both ends until the walks meet.
3. Check that every node on the way holds the same value. If so, count the edges.

The picture below runs this on the fourth example. Many nodes hold 4, so each node gets a letter. Watch node C: it holds 4 too, but no other 4 can reach it.

<figure data-figure="every-pair"></figure>

This is correct, because every path has two ends and no pair is skipped. But 10,000 nodes make about 50 million pairs, and each pair walks part of the tree again. With h the depth of the tree, the time is O(n² × h). The space is O(n), for the links to each parent. That is too slow.

## One bottom-up pass

Don't look for a path's two ends. Look for its highest node, the one closest to the root. Every path has exactly one.

The picture below shows the second example. It tints a longest path, then marks its highest node. Last, it asks what a path must give up to go higher.

<figure data-figure="highest-node"></figure>

Only at its highest node can a path use both sides. So fix one node as the highest. The best path there goes as far as it can down each side, through equal values. We call that the bend at the node. The answer is the largest bend of any node.

Now, how far can a path go down each side? The child already knows, if it was handled first. So each node does three things:

1. **Count each side.** If the child holds the same value, the side is the child's number plus 1, for the edge between them. If the values differ, or there is no child, the side is 0.
2. **Add the two sides.** That is the bend, and `best` keeps the largest one.
3. **Hand up the longer side.** A path that goes on to the parent only passes through this node, so it can use just one side.

Handling children before their parent is called post-order. Recursion gives it to us, because both calls come before the sum.

The picture below runs it on the same tree. Watch node B: its bend is 2, but it hands up only 1.

<figure data-figure="hand-up"></figure>

### Why nothing is missed

Every path has a highest node, and every node's bend is measured. A bend uses the longest run down each side, so no equal-value path with that node on top is longer.

### The traps

- **Handing up both sides.** If B handed up its bend, 2, then A would count a path that forks at B. On `example-2` that returns 3 instead of 2.
- **Never letting a path bend.** Keeping only the longer side as the best returns 2 on `bend-at-middle`, where the answer is 3.
- **Skipping a value check.** Each side needs its own. On `no-match` no two linked nodes are equal, so the answer is 0. Without the check on the right child, the code finds a path anyway.

### Cost

Each node is handled once, with constant work, so the time is O(n). The recursion goes as deep as the tree, so the space is O(h).
