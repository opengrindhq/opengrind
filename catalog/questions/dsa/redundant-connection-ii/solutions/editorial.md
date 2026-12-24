## Try removing each edge

In a rooted tree, every node has one parent except the root, which has none. One extra edge breaks that. It may give a node a second parent, or make a loop, or both. The list doesn't say which edge was added.

So test them. Take one edge out and check three things:

- No node has two parents.
- Exactly one node has no parent. That is the root.
- A walk down from the root reaches all `n` nodes.

We want the last edge in the list that can go, so start at the bottom and stop at the first edge that passes. The picture below runs this on the fourth example. Watch why each edge has to stay.

<figure data-figure="take-out"></figure>

The step that takes out `[1, 2]` shows why the walk is needed. Every node has at most one parent there, but 2, 3 and 4 go round in a loop, and nothing leads in.

This is correct, but each test builds and walks the graph again. That is O(n) work for up to `n` edges, so O(n²) time. The graph takes O(n) space.

## Fix the second parent, then look for a loop

Most of those tests were wasted. If a node has two parents, one of its two edges must go, because taking out any other edge leaves both. So **a second parent cuts the choice to two edges**, and one more look decides between them.

### Find the two candidates

Read the edges once and write down each node's first parent. The picture below does this on the same example.

<figure data-figure="two-parents"></figure>

### Test the later one

If both could go, we want the later one. So leave it out, and ask whether the other edges make a loop.

To spot a loop while reading edges, keep groups of joined nodes. Each node has a link up to another node in its group, and the top node links to itself. If an edge's two ends lead up to the same top, they were already joined, so the edge closes a loop. If the tops differ, link one to the other. This is called union-find, and it calls the top node a root.

Here a loop appears without the later edge. So the later edge isn't what has to go, and the earlier one is the answer.

<figure data-figure="test-later"></figure>

If no loop appears, the later edge can go. The first example shows that case.

<figure data-figure="later-can-go"></figure>

### When no node has two parents

Then all `n` edges point at different nodes, so even the old root has a parent. The extra edge points at the root and closes a loop. Any edge on that loop can go. The one that closes it comes after the others in the list, so it is the answer.

<figure data-figure="no-second-parent"></figure>

### Why it's correct

With the later edge out, `n - 1` edges are left and no node has two parents. If they close no loop, each edge joins two groups, so all `n` nodes end up in one. That is a rooted tree.

If they do close a loop, removing the later edge isn't enough. One of the two must go, so it is the earlier.

Two shortcuts each fail on a test:

- **Always return the later of the two edges.** On `later-edge-cycle` that is `[1, 3]`, but 3 and 4 still point at each other.
- **Return the first edge that closes a loop, and ignore second parents.** On `cycle-under-first-parent` that is `[2, 3]`. Node 2 is left with two parents.

### Cost

Both passes read each edge once, and each edge in the second pass costs two walks up. On the way, the code points each node it passes at its grandparent, which shortens later walks. This is called path halving. With it, `n` edges take O(n log n) time at worst, and close to linear in practice. The parents and links take O(n) space.
