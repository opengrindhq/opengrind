## Walk every route

A graph of only 15 nodes can hold 8,192 routes, and every one of them must be in the answer. The hard part is to try every way through and lose none.

A first idea is to write out every ordered list of nodes from the first to the last. Then keep the lists whose arrows all exist. With 15 nodes that is about 17 billion lists, and most of them break at the first arrow.

So build a route one arrow at a time, and only follow arrows that exist. Every route is a walk that starts at node `0`. If we take every arrow out of every node we reach, we take every route.

The picture below walks the fourth example. Watch the tree: each way down from the top is one walk. It ends in green when it finds the last node, and in red at a dead end.

<figure data-figure="every-walk"></figure>

Node 3 appears twice in the tree. It was reached by two different routes, so its arrow is followed twice.

### One list, added to and taken from

The walk needs to know the route that led to the current node. One list is enough. Add a node to the end when the walk goes along an arrow, and take it off when the walk comes back.

The picture below is the same walk, with that list drawn. Watch the end of the list: whatever an arrow adds, coming back removes.

<figure data-figure="one-list"></figure>

That is why each arrow gets a clean start. The list always holds exactly the nodes from node `0` to where the walk is now.

Following one way as far as it goes before trying the next is called depth-first search. Undoing each choice on the way back is called backtracking.

Save a copy of the list, not the list itself. There is only one list, and it goes on changing. On `graph = [[1], []]`, saving the list itself returns `[[0]]`, because node 1 is taken off after the save. The answer is `[[0, 1]]`.

### Why nothing is missed

At each node the walk takes every arrow, so it follows every route to its end. Two routes differ at some arrow, so they are different ways down the tree, and none is saved twice. The graph has no cycles, so every walk ends.

Many graph searches mark each node they reach and never go to it again. Here that loses routes. The picture below runs that mistake on the same graph.

<figure data-figure="marked-seen"></figure>

A mark would only help against walking in circles, and this graph has none.

### Cost

Labels aside, a route is a choice of which nodes between the first and the last to visit. The arrows fix their order. So there are at most 2^(n-2) routes, and each takes up to `n` steps to copy. The walk itself enters at most 2^(n-1) boxes of the tree, dead ends included. That is O(2^n × n) time in the worst case.

The list and the calls in progress hold at most one entry per node. So the space is O(n), not counting the routes returned.
