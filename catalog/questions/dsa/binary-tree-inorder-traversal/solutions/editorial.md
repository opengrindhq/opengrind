## Recursive walk

You reach the root first, but you can't record it yet. Everything on its left has to come before it.

The same is true at every node below. So one function can do it for all of them: visit the left child, record the node, visit the right child. A missing child returns at once.

The picture below runs it on the fourth example. Watch the node that turns green at each step. Its left side is already blue, and its right side has no blue yet.

<figure data-figure="between-its-sides"></figure>

Where the recording line sits is the whole solution. Put it before both visits and you get preorder. On the tree `[4, null, 6, 5]`, that gives 4, 6, 5, but 5 is on the left of 6 and must come first. The answer is 4, 5, 6.

Each node is recorded once, so it takes O(n) time. The calls still open are one path down from the root. So the extra space is O(h), where h is the height of the tree.

This is the answer to give first. Interviewers then often ask for it without recursion.

## Explicit stack

In the recursive version, a node waits while its left side is visited. The open calls remember which nodes are waiting. Without recursion, we have to remember them ourselves.

Which waiting node comes next? Always the one we passed most recently, because it is the deepest. It sits in the left side of every other waiting node, so it comes before all of them. A pile gives us exactly that node: the last one put on is the first one taken off. This pile is called a stack.

So the loop repeats three moves:

1. Go left as far as you can, putting every node you pass on the stack.
2. Take the top node off. Its left side is done, so record it.
3. Move to its right child, and start again from there.

If there is no right child, the first move does nothing and the next node comes off the stack. In the picture below, watch node 6. It goes on the stack first, and comes off only when 9, 4 and 1 are recorded.

<figure data-figure="walk-with-a-pile"></figure>

### Why it's correct

A node comes off the stack only when its left side is finished: either it had none, or all of it went on and came off above the node. Its right side is entered only after the node is recorded. So every node lands between its two sides, which is the order we want.

### The traps

Record a node when it comes off the stack, not when it goes on. Recording it on the way down puts it before its left side.

An empty stack doesn't mean the walk is over. After node 6 is recorded the stack is empty, but its whole right side is still to come. The loop stops only when the stack is empty and there is no node to go to.

### Cost

Each node goes on the stack once and comes off once, so it takes O(n) time. The nodes on the stack all lie on one path down from the root, so the extra space is O(h). In a tree that is one long chain of left children, that is every node.
