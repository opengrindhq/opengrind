## Record parents, then walk up

We know both ends of the path, the root and `x`. The hard part is the middle: at each node on the way down, is `x` on the left or on the right? Nothing tells us, because the values have no order.

So the first idea is to search. Go down from the root, left child first, and add every node we enter to the path. The picture below tries it on the first example.

<figure data-figure="dead-ends"></figure>

It finds 7, but the path also holds 1 and 4, which lead nowhere. We could repair it by removing a node when the search backs out of it. That search is correct and also takes O(n) time. But written with recursion, it goes as deep as the tree, and a chain of 100,000 nodes can overflow the call stack.

The wrong turns come from going down, where a node can have two children. Going up there is no choice, because every node except the root has exactly one parent. So start at `x` and climb.

### Write down the parents

The list names children, never parents. We need to know which node each pair belongs to.

The pairs follow the nodes in level order. So keep the nodes in a line, a queue, with the root first. Take the next node from the line, and the next unread pair is its own. Each real child in the pair joins the end of the line, which keeps the line in level order too.

As we read a pair, we write its node down as the parent of each child, in a hash map called `parent`. In the picture below, watch the bracket and the line move on together.

<figure data-figure="parents"></figure>

### Climb

Now start at `x`, add it to the path, and go to its parent. Repeat until a record says -1, which only the root's does.

<figure data-figure="climb"></figure>

The climb meets `x` first and the root last, so the last step is to reverse the path.

### Why it's correct

Each child gets the parent whose pair it came from, so every step up follows a real link of the tree. There is only one way up from any node, and it ends at the root. So the nodes we collect are the whole path and nothing else.

Two slips are common. Without the reverse, the test `left-chain` returns 11, 6, 2, 9 in place of 9, 2, 6, 11. Stopping at the root before adding it returns an empty list on `single-node`, where the root is `x`.

### Cost

The pass reads each entry of the list once, and the climb visits each node at most once. With `n` nodes that is O(n) time. The line and the parent records hold every node, so the space is O(n).

Without the records, we would have to scan the list for the parent at every step up. On a chain of 100,000 nodes that is billions of reads, or O(n²) time.
