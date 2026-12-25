## Match the list from every node

The list can start on any node of the tree, and nothing tells us which one. Even from the right start, each step down may go left or right.

So split the question in two. First: does the list match going down from this one node? Then ask that for each node of the tree.

### One start

Hold one list node and one tree node, and compare their values. If they differ, this way fails. If they are equal, the next list value must sit on a child. So ask the same question for the next list node and the left child, then for the right child. This is a depth-first search: go down one side as far as it matches, then come back and try the other.

The picture below runs this on the first example. Watch the start change while the list waits at its first value. Three starts fail at once, then 3 matches and the list begins to move.

<figure data-figure="starts"></figure>

### When a match leads nowhere

A child can hold the right value and still be the wrong way. In the picture below, both children of 5 are 6. The left 6 matches, but nothing is under it.

Watch the list when the search comes back up. It goes back too, so the right 6 is compared with the same list value. The code does this without any undoing, because each call keeps its own list node and tree node.

<figure data-figure="dead-end"></figure>

Taking the left child whenever it matches, and never trying the right one, returns `false` here. The answer is `true`.

### Why nothing is missed

A matching path begins at some node, and we try each node as the start. From there we follow both children whenever the value matches. We give up only when a value differs or a place is empty, and no path can go on from there.

Two checks must come in the right order. Ask whether the list is used up before asking whether the place is empty. A match can end on a node with no children, as `[7, 3, 1]` does in the first example's tree. With the checks swapped, that match is lost.

### Why it is not slow

Trying both sides from each node sounds like a lot of repeated work. The picture below counts it, on the second example, where the answer is `false` and every start is tried.

<figure data-figure="pairs"></figure>

A node one level below its start meets the second list value. Two levels below, it meets the third. A node has only one ancestor at each distance above it. So the node and the list value together fix the start, and no comparison happens twice.

### Cost

With `n` tree nodes and `m` list values there are `n × m` pairs, each compared at most once. That is O(n·m) time, at most 250,000 comparisons here.

The starts still waiting sit on a stack, which can hold O(n) of them. The matching calls go at most `m` deep, plus one for the end of the list. So the space is O(n + m).
