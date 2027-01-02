## Try every way to add edges

We may add two edges anywhere, and a large graph has billions of places to put them. Most of those places do nothing useful, but it isn't clear at first which.

The simplest way is to try them all. List every pair of nodes with no edge yet. Add each of those pairs alone, then each two of them together. After each try, look for nodes with an odd number of edges. If none is left, the answer is `true`.

The picture below does this on the second example, where only two pairs have no edge. Watch the orange nodes, which are still odd after each try.

<figure data-figure="every-addition"></figure>

It is correct, because no choice is skipped. But 100 nodes can have almost 5,000 missing edges, which makes about 12 million tries. Each try also copies the odd nodes, so in general that is O(n⁵ + m) time for `n` nodes and `m` edges. The missing pairs take O(n²) space. We need to know where a new edge can help.

## Count the nodes that need fixing, then check the pairs

One edge adds one to the count at both of its ends, and nowhere else. So it flips exactly two nodes between even and odd. The picture below counts the edges of the first example this way.

<figure data-figure="count-edges"></figure>

Flips come in twos, so the number of odd nodes is always even. A new edge flips two nodes as well. Two new edges have four ends, so they can fix at most four odd nodes. That leaves only a few cases:

- **No odd nodes.** Add nothing. The answer is `true`.
- **Two odd nodes.** Join them with one new edge. If they are already joined, they need a third node.
- **Four odd nodes.** Split them into two pairs, and join each pair.
- **Six or more.** Four ends are not enough. The answer is `false`.

### Two odd nodes that are already joined

Call them `u` and `v`. Each still needs a new edge, and it can't be the edge between them. So both new edges go to some other node. If they went to two different nodes, those two would turn odd. They must meet at the same node `w`, which gains two and stays even.

So `w` must be joined to neither `u` nor `v`. The picture below looks for one in the fourth example.

<figure data-figure="third-node"></figure>

Sometimes there is no such node. In the second example, node 1 is odd and joined to everything, so no new edge can reach it.

<figure data-figure="no-third-node"></figure>

### Four odd nodes

Each of the four must get exactly one of the four ends. So the new edges pair them up, and there are only three ways to do that. A way works if neither of its two pairs is joined yet. The third example has an edge between every two nodes, so all three ways fail.

<figure data-figure="three-pairings"></figure>

One free way is enough, so check all three before answering `false`. Say the odd nodes are 1, 2, 3 and 4, and only 1–2 and 3–4 are joined. Pairing them that way fails, but adding 1–3 and 2–4 works.

### Why nothing is missed

Every odd node must be an end of a new edge, and every even node must be an end of none or of two. With at most two new edges, the cases above are the only ways to do that. Each case checks every choice it has.

### Cost

Building the set of neighbours for each node takes O(n + m) time. Finding the odd nodes and looking for a third node each take one pass over the nodes. One lookup in a set takes constant time on average. So the total is O(n + m) time, and O(n + m) space for the sets.
