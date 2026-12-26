## Recursion that joins lists as it goes

Writing a node before its children is easy. The hard part is the second child. It must wait until everything below the first child is written, however much that is.

The definition can do the work for us. The list for a node is its own value, then its first child's whole list, then the next child's, and so on. So ask each child for its list by recursion, and join the lists in order. An empty tree gives an empty list.

The picture below does this on the first example. Each row is one list. Look down a column to see how often one value is written.

<figure data-figure="join-lists"></figure>

It is correct, because each join follows the definition. But every join builds a new list and copies everything collected so far. A root with 9,999 leaf children makes 9,999 joins, and they copy about 50 million values. That is O(n²) time in the worst case, and O(n) space.

## Recursion that appends to one shared list

Each value has one final place, so write it once. Keep one list that every call shares. A call appends its node's value, then calls each child in order.

The picture below runs this on the fourth example. Watch the orange nodes, the children still waiting for their turn.

<figure data-figure="one-call-each"></figure>

Nothing in the code mentions the orange nodes, yet none is forgotten. A call that is still open remembers which child it has reached. When that child's call ends, the loop moves on to the next one.

Each node is written once, by one call, so this is O(n) time. The calls open at any moment are the path from the root to the current node. That is O(h) space for a tree of height `h`, besides the answer.

## Stack of nodes still to visit

The follow-up asks for no recursion. Then we must remember the waiting nodes ourselves.

The next node we need is always the one that started waiting last: the children of the node just written come before anything that waited earlier. A stack gives back the last thing put on it, so it fits.

Start with the root on the stack. Pop the top node and write its value. Then push its children from the last to the first, so the first child ends on top. Repeat until the stack is empty.

Watch 9 and 5 in the picture below. They go on in the first step, and they stay at the bottom until 3, 7, 4 and 1 are written.

<figure data-figure="stack-walk"></figure>

This is depth-first search with an explicit stack.

### Why the order is right

Each node on the stack stands for itself and everything below it. From top to bottom, these parts are in the order they must be written. Popping a node writes it and puts its children in its place, the first child on top. That is preorder for its part, and the parts underneath haven't moved.

### Two ways to get it wrong

**Pushing the children first to last.** It feels natural, and the last child lands on top. The picture below tries it on a root 1 with children 2 and 3.

<figure data-figure="first-child-first"></figure>

**Taking the oldest waiting node.** That reads the tree level by level. With a child 4 under node 2, preorder is 1, 2, 4, 3, but this gives 1, 2, 3, 4.

### Cost

Each node is pushed once and popped once, so this is O(n) time. The stack holds the waiting children along one path. A root with 9,999 children puts them all on at once, so the space is O(n) in the worst case. A long chain never keeps more than one node waiting.
