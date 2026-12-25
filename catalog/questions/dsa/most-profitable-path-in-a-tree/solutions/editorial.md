## Add up every leaf's path

What a gate gives Alice depends on where Bob is at that moment. That sounds as if we must move both of them second by second, for every leaf she could pick.

We don't. A tree has only one path between two nodes, so Bob has no choices. He reaches each node on his way to node `0` at a fixed second. Alice never waits or turns back, so she reaches a node after as many seconds as it is steps from node `0`. That is the same for every leaf below it.

So we compare the two times at each of Bob's nodes. The picture below follows him in the second example.

<figure data-figure="who-is-first"></figure>

Call what a gate gives Alice her **share**. There are three cases:

- She is first, or Bob never comes: the whole amount.
- They arrive together: half.
- Bob is first: nothing.

To get these times in code, first go outward from node `0` and note each node's parent, the next node on the way back. Following parents from `bob` gives his times.

Now the simplest way to choose a leaf is to try them all. Take each leaf's path from node `0`, add the shares on it, and keep the best total. Watch the orange cells below: they are gates we had already added.

<figure data-figure="leaf-by-leaf"></figure>

This is correct, but it repeats work. In the test `caterpillar-deep`, 50,000 leaves hang along one long path. Their paths hold about 1.25 billion nodes in all. For `L` leaves at depth up to `d`, that is O(L × d) time, and O(n) space.

## One pass from the root

Two leaves below the same node share the whole way down to it. So **Alice's total at a node is her total at its parent, plus one share.** If we write that total down once, every node below can use it.

This only needs a parent to be done before its children. Breadth-first search, which visits the nodes nearest node `0` first, gives such an order. It also gives each node's parent and its depth, which is Alice's time.

In the picture below, watch the green cells. The total at node 2 is written once and used by both leaves below it.

<figure data-figure="hand-down"></figure>

The leaf totals are the same as before, −8, −15 and −7. This time they took five additions, not eight. The answer is the best total at a leaf.

A depth-first search works too, because it also reaches a parent before its children. If it is recursive, a path of 100,000 nodes needs 100,000 nested calls. The breadth-first loop needs none.

### Why it's correct

Alice has one path to each leaf, and her time at every node on it is its depth. Bob's times don't depend on her choice. So each share is fixed, and a leaf's total is the sum of the shares above it and its own. The pass works out that sum for every leaf, so the best one can't be missed.

### Near misses

**Giving Alice a shared gate in full.** On `tie-half`, both reach a gate of −6 together. Charging her all of it gives −2, but the answer is 1.

**Counting node `0` as a leaf.** It can have only one neighbour, as in `root-one-neighbour`. Alice still has to walk on. Stopping her there gives 10, but the answer is 6.

**Timing Bob to every node.** Bob never turns away from node `0`, so gates off his way stay closed until Alice comes. On `negative-tie`, giving him a time at every node returns −4, but the answer is −14.

**Starting the best at 0.** Every leaf can lose money, as in the example above. The best has to start from a real leaf's total.

### Cost

The search looks at each edge twice, Bob's walk visits each node at most once, and the last pass does constant work per node. That is O(n) time. The neighbour lists, parents, depths, times and totals take O(n) space.
