## Recursive walk

You reach the root first, but its value comes last. Every node has to wait until both of its sides are done.

Recursion does this waiting for you. The function visits the left child, then the right child, then records the node. An empty side returns at once.

The picture below runs it on the first example. At each step, look at the children of the node being recorded. They are always blue: recorded already.

<figure data-figure="both-sides-first"></figure>

The order of those three steps is the whole solution. Record the node first and you get preorder. On the tree `[6, 2, 9, null, 4]`, that gives 6 first, but 6 belongs at the end. Record it between the two visits and you get inorder.

Each node is recorded once, so it takes O(n) time. The calls still open are one path down from the root. So the extra space is O(h), where h is the height of the tree.

This is the answer to give first. Interviewers then often ask for it without recursion, and the next two approaches do that.

## Root, right, left, then reverse

Without recursion we need our own stack: a pile where the last node added is the first one taken off. Recording a node as we take it off is easy. Making it wait for both sides is harder.

So turn the problem around. Read postorder backwards and you get the node, then its right side, then its left side. In that order the node comes first, so nothing has to wait.

Take a node off the stack and write it down. Then push its left child, then its right child. The right one is on top, so its whole side comes out first. At the end, reverse the list.

<figure data-figure="mirrored-walk"></figure>

The push order looks backwards, and that is the usual slip. Push the right child first and the left side comes out first. The reversed list then has the two sides swapped.

Each node is pushed once and taken off once, so it takes O(n) time. The backwards list holds every value until the end, so the extra space is O(n). It also can't give you the first value until it has seen the whole tree.

## Last visited node on a stack

To record nodes in the true order, each node must wait on the stack until both sides are done. We go down the left side first, pushing every node we pass.

The trouble is that we find a node on top of the stack twice. The first time, its left side is done and its right side is not. The second time, both are done. The stack looks the same both times, so how do we tell them apart?

A side always ends with its own top node, because that node is recorded after everything below it. So if the last node we recorded is this node's right child, the right side has just finished. One variable, `last`, is enough.

Look at the top node. If it has a right child, and that child is not `last`, go into the right side. Otherwise record the node, take it off, and make it `last`. In the picture below, watch node 3: it comes to the top twice, and `last` tells the two visits apart.

<figure data-figure="last-says-done"></figure>

### Why it's correct

A node is recorded only when it has no right child, or its right child was recorded just before. Its left side was finished before it came to the top. So both sides always come first, left before right.

Without `last`, the walk would go into node 6 again every time node 3 came to the top, and never end. Compare the nodes themselves, not their values. In a tree where every value is 4, comparing values makes a left child look like the right one, and the right side is skipped.

### Cost

Each node is pushed once and taken off once, so it takes O(n) time. The stack holds only one path down from the root, so the extra space is O(h). In a tree that is one long chain, that is every node.
