## Mark p's ancestors, then climb from q

The answer is somewhere above both nodes. But a node in a binary tree links only down, to its children. From `p` or `q` there is no way up.

The plain way is to start at the top instead. Try every node as the answer: search beneath it for `p` and for `q`, and keep the lowest node that finds both. That is correct, but each search reads the same nodes again. On a tree that is one long chain, the searches can add up to O(n²) steps.

So give every node a way up. Visit each node once, and write down who its children's parent is. The nodes still to visit wait on a stack, a list where the last one added is taken first.

The picture below does this on the fourth example. Watch the blue spread: a node turns blue when its parent is written down. Only the root never does.

<figure data-figure="record-parents"></figure>

Now each node has exactly one path up to the root. The nodes on the path from `p`, with `p` itself, are all of its ancestors. The path from `q` holds all of its ancestors too. **The answer is the first node on the way up from `q` that is also on the way up from `p`.**

To find it, climb from `p` to the root and mark every node. Then climb from `q`, starting with `q` itself, and stop at the first marked node. The picture below shows both climbs. Watch for the moment the second one meets a blue node.

<figure data-figure="two-climbs"></figure>

### Why it stops at the right node

A marked node is `p` or above `p`. The climb from `q` only passes `q` and nodes above it. So the node where it stops has both beneath it. Every node the climb passed on the way was unmarked, so none of them is above `p`. Nothing lower can be the answer.

The climb always stops, because the root is above every node and so is always marked.

The case that breaks near-misses is one node above the other. The picture below runs `ancestor-trap`, where `p` is 2 and `q` is 1, just under it. It works because `p` is marked before the climb moves up.

<figure data-figure="one-above"></figure>

If `q` is the upper one, as in the second example, `q` is already marked. The second climb stops before it moves at all.

### Cost

The walk visits each of the n nodes once. Each climb goes up at most n nodes. That is O(n) time. The parent records, the stack and the marks each hold at most n nodes, so the space is O(n).

### The recursive version

You will often see this solved with recursion, and it is worth knowing. Each call answers for one subtree. If its root is empty, `p` or `q`, it returns that root at once. Otherwise it asks both children. If both sides return a node, `p` and `q` are on different sides, so this node is the answer. If only one side does, it passes that node up.

It also takes O(n) time, with no parent records. But its calls can nest as deep as the tree. With `p` and `q` near the bottom of a chain of 100,000 nodes, it can run out of call stack. The walk above keeps its own stack, so depth is no problem.

Two mistakes are common in it. `forgets-self` checks the children before the node itself, so on `ancestor-trap` it returns 1 instead of 2. `left-first` returns whatever the left side finds without asking the right. On `left-first-trap`, it returns the left child instead of the root.
