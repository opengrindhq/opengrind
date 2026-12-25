## Record parents, then climb from the second value

Two things make this hard. The answer is above both values, but a tree links only down. And one of the values may not be in the tree at all.

The plain way starts at the top. Try every node as the answer: search its subtree for `p` and for `q`, and keep the deepest node that finds both. That is correct, but each search reads the same nodes again. On a tree that is one long chain, the searches can add up to O(n²) steps.

One walk can settle both problems. Visit each node once. Note every value seen, and write down each child's parent. The nodes still to visit wait on a stack, a list where the last one added is taken first.

The picture below does this on the first example. Watch the blue spread: a node turns blue when its parent is written down.

<figure data-figure="record-parents"></figure>

### When a value is missing

A value is missing only if every node was looked at and none held it. So check after the walk, not during it. The picture below shows the walk on the fourth example, where `q` is 3.

<figure data-figure="absent-value"></figure>

This is the step people skip. A popular short search stops as soon as it meets `p` or `q`. That works when both are known to be in the tree. The picture below runs it here, where that is not known.

<figure data-figure="fooled-search"></figure>

It returns 8, and would also return 8 if 3 were below it. It can't tell the two cases apart. `q-missing-trap` catches the same mistake.

### Two ways up that meet

Now both values are in the tree. Each node has exactly one way up to the root, and it holds all of the node's ancestors, the nodes above it. **The answer is the first node on the way up from `q` that is also on the way up from `p`.** Both ways include the value they start from.

So collect `p` and everything above it. Then climb from `q`, checking `q` itself first, and stop at the first collected node.

<figure data-figure="two-climbs"></figure>

A collected node has `p` in its subtree. Every node on the climb has `q` in its subtree. So the node where the climb stops has both. The nodes passed before it don't have `p`, so nothing deeper can be the answer. The climb always stops, because the root is above every node.

The case that breaks near-misses is `p` above `q`. The picture below runs `ancestor-trap`, where `p` is 4 and `q` is 3, just under it. It works because `p` itself is collected.

<figure data-figure="one-above"></figure>

If `q` is the upper one, it is already collected, and the climb stops before it moves.

### Cost

The walk visits each of the n nodes once, and each climb goes up at most n nodes. That is O(n) time. The parents, the values seen, the stack and the collected nodes each hold at most n items, so the space is O(n).

### The recursive version

The short search can be repaired. Let each call search both sides first, and return how many of `p` and `q` its subtree holds. The first node whose count reaches 2 is the answer. If the root's count is less than 2, a value is missing, so return an empty list.

It is also O(n) time, with no parents to store. But its calls nest as deep as the tree. On a chain of 10,000 nodes, it can run out of call stack in some languages.
