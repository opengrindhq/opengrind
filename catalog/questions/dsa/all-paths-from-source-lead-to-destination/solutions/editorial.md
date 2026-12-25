## Search from the source with three marks

Finding one good walk is easy. This question is about every walk, and one bad walk is enough to make the answer false.

The simplest way is to follow every walk on its own, from the source until it stops or meets itself. That is correct, but there can be far too many walks. Each time two routes split and join again, the number of walks doubles. Thirty such joins in a row need only 120 roads, and already make over a billion walks.

### A tempting idea that fails

The tempting idea is to search until we reach the destination, and then answer true. The picture below tries that on a source with two roads.

<figure data-figure="only-reachable"></figure>

The idea visits a node where a walk stops in the wrong place, and says nothing. So reaching the destination is not enough. We must look for walks that go wrong.

### Two checks before the search

A walk stops only at a node with no road out. So if the destination has a road out, no walk can stop there, and the answer is false.

<figure data-figure="goes-on"></figure>

If the source has no road out, its only walk stops at once. The answer is then true exactly when the source is the destination.

### Finish each node once

What comes after a node doesn't depend on how we got there. So once every walk from a node is known to stop at the destination, we never need to search that node again.

Give each node one of three marks: unseen, on the walk, or finished. Then follow one walk as deep as it goes, and step back to try the next road. This is a depth-first search. A node is finished when every road out of it leads to a finished node. The destination is finished at once.

The picture below runs this on the first example. Watch road 2 → 4: node 4 is already finished, so nothing is searched twice.

<figure data-figure="finish"></figure>

There are two ways to fail. The first is a dead end: a node with no road out that is not the destination.

<figure data-figure="wrong-stop"></figure>

The second is a road back to a node that is still on the walk. That is a loop, also called a cycle, and a walk can go round it forever.

<figure data-figure="comes-back"></figure>

### Why it is correct

When a search ends in false, it has found a real walk that stops in the wrong place or never stops. When it ends in true, the source is finished. Each node was finished only after all the nodes its roads lead to. So a walk that follows roads between finished nodes can't come back to a node, and it must stop at the destination.

The near miss is one mark, "seen", in place of two. With roads 0 → 1, 1 → 1 and 1 → 2, node 1 is seen when its own road leads back to it. Taking seen as finished answers true, but a walk can stay at node 1 forever.

### Cost

Each node is finished at most once, and each road is tried at most once. With `n` nodes and `m` roads that is O(n + m) time. The road lists, the marks and the walk take O(n + m) space. The walk is kept in a list of our own, because 10,000 nodes in a line would be too deep for a function that calls itself.
