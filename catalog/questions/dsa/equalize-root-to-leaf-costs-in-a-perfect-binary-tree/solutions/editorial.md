## Measure both sides of every node

Every path must end up costing the same, but the paths share nodes. Raising one node changes every path that goes through it.

Costs only go up, so all paths must reach at least the dearest one. A first idea is to raise each short path at its leaf. The picture below tries that on the first example. Watch the last two leaves, which share a parent.

<figure data-figure="pay-at-leaves"></figure>

A raise on a leaf lifts one path. A raise on node 3 lifts two, for the same price. So pay as high up as you can, but how high is that?

Look at one node with children. Its left and right sides must end up costing the same. A raise at the node, or anywhere above it, lifts both sides equally, so the gap stays. **The gap has to be paid inside the cheaper side, and the top of that side is the cheapest place.** One raise there lifts all its paths at once.

So each node with children needs a fixed number of raises: the gap between its two sides. A side's cost is its dearest path down to a leaf, since the cheaper paths in it will be raised to match. Add up the gaps over all nodes.

The picture below does this on the same example. Watch how often the leaves are read.

<figure data-figure="gap-at-each-node"></figure>

Each node walks everything under it. A leaf is read once for every node above it, and a tree of `n` nodes has about log n levels. That is O(n log n) time. The recursion goes one level at a time, so it is O(log n) space.

## Bottom-up with carried costs

The same dearest paths were measured over and over. But once the gap at a node is paid, every path down from it costs the same. One number says it all: the node's own cost plus the larger of what its two children hold.

So work from the bottom up. **Let each node hold the cost of its dearest path down, and its parent needs to read only its two children.** Children have larger numbers than their parent, so going from node `n / 2` down to node 1 always meets the children first.

In the picture below, the grid under the tree says what each node holds. Watch a node's number change when it is settled, and watch the raises appear beside the cheaper children.

<figure data-figure="carry-up"></figure>

With the raises added, all four paths cost 6. Choosing the cheapest fix at each node, and never going back, is a greedy method.

### Why it's correct

No raise outside a node's two sides can close the gap between them, so at least that many raises are needed there. Paying exactly the gap, on the cheaper child, leaves the dearest path's cost as it was. So no gap higher up gets any larger because of it.

The trap is to compare the children's own costs. In the test `trap-raw-costs`, `cost = [1, 2, 1, 1, 1, 2, 1]`. Nodes 2 and 3 cost 2 and 1, which looks like a gap. But the dearest path down from each of them costs 3. Only node 7 needs a raise, so the answer is 1, and comparing raw costs gives 2.

### Cost

Each node with children is visited once and reads two numbers, so this is O(n) time. The copy of the costs takes O(n) space. Writing the sums into `cost` itself would need only O(1) extra, if changing the input is allowed.
