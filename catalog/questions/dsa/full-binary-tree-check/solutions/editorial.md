## Check every node on a stack

The rule is short, but one broken node can hide anywhere in the tree. The root may look fine while a node far below it has a single child. So we need a check for one node, and a way to bring every node to that check.

### The check for one node

Each node has two **child slots**, left and right. Three things can happen:

- both slots are filled: two children, so the node passes;
- both slots are empty: the node is a **leaf**, a node with no children, so it passes;
- one slot is filled and the other is empty: the node has one child, and the tree is not full.

So a node breaks the rule exactly when one slot is empty and the other isn't. That single comparison treats left and right the same way. It needs only the node itself, not its parent, its level or its value.

### Reaching every node

Keep a **stack**, a pile where we add and take from the top. It holds the nodes still to check, and it starts with the root. Then repeat:

1. Take the top node off the stack.
2. If exactly one of its slots is filled, return `false`.
3. Otherwise, push the children it has.

If the stack runs empty, every node has passed, so return `true`. This walk finishes one side of a node before it starts the other, so it is called depth-first search.

The picture below runs it on `[4, 6, 9, null, null, 2, 8]`. Watch the two child slots at each step, and the orange nodes waiting for their turn.

<figure data-figure="all-pass"></figure>

### Stopping early

To answer `true`, we must check every node. To answer `false`, one broken node is enough. The next picture runs the same walk on the second example. It stops at 3, and never takes the 4 below it.

<figure data-figure="one-child"></figure>

### Why it's correct

Every node except the root is some node's child. When a node passes, its children go on the stack, and everything on the stack is taken unless we stop with `false`. So `true` means that every node passed. And we return `false` only while looking at a node with exactly one child.

### Two shortcuts that fail

The first looks for a left child with no right partner, and forgets the opposite case. The picture runs it on `[1, null, 2]`. The root's only child is on the right, and the shortcut lets it through.

<figure data-figure="left-side"></figure>

The second confuses full with **perfect**. A perfect tree is full and also has all its leaves on one level. Our rule says nothing about levels. On the five-node tree from before, this shortcut turns away the leaf 6.

<figure data-figure="same-level"></figure>

### The recursive version

The same check is often written as a function that calls itself. It returns `false` for a node with one child and `true` for a leaf. For any other node, both children's calls must return `true`. It is just as fast, but a full tree of 100,000 nodes can be about 50,000 levels deep. That many open calls can overflow the call stack.

### Cost

Each node is pushed once and taken once, with one comparison. So the time is O(n) for `n` nodes.

The stack holds the nodes that wait while the walk goes down the other side. That can be one node for every level. A full tree that leans to the right has about `n / 2` levels, so the space is O(n) at worst.
