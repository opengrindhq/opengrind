## Search the whole list for each node's children

The list tells each node who its parent is. A tree needs the opposite: each parent must know its children. Turning the list around is the whole problem.

The simplest way is to ask the list directly. To find the children of node 0, read the whole list and note every place that holds 0. Then do the same for node 1, node 2 and so on. The first child found goes on the left, and the second goes on the right.

The picture below does this for the second example. The same list is drawn once for each search. Watch how few places turn green.

<figure data-figure="scan"></figure>

This is correct, because every search reads every place. But it reads the list again for each node. With 100,000 nodes that is 10 billion reads: O(n²) time. The nodes take O(n) space.

## Collect children, then attach in index order

Every place in the list already says where its node belongs. So one read of the list is enough, if we write down what we see. Give each node an empty list for its children. When node `i` names a parent, add `i` to that parent's list.

The picture below reads the second example once. Watch the row of node 2, which gets two children.

<figure data-figure="collect"></figure>

We go through the labels in increasing order, so each list fills in increasing order too. The smaller child is always first. That gives us the left and right sides with no sorting.

Now make the links. The first child in a node's list goes on the left. The second, if there is one, goes on the right.

<figure data-figure="attach"></figure>

The pieces under 0 and 1 were linked before we reached the root. That is fine, because all the nodes were made at the start. A link joins two nodes that exist, and whatever hangs below them comes along.

### Why it is correct

Every node except the root names exactly one parent, so it lands in exactly one list and gets exactly one link. The parent links form one tree, so everything hangs under the root. An only child is first in its list, so it goes on the left, as the rule asks.

### A shortcut that fails

It is tempting to skip the lists and compare each child with its parent: smaller goes left, larger goes right. That is the rule of a binary search tree, and this tree isn't one. The picture below tries it on the same example.

<figure data-figure="beside-parent"></figure>

The side depends on the sibling, not on the parent. The smallest test that catches this is `root-then-child`, where `parent = [-1, 0]`. The only child, 1, must be on the left, but the shortcut puts it on the right.

### Cost

Let n be the number of nodes. The first pass reads each place once, and the second takes each node once. Each does a fixed amount of work, so the time is O(n). The nodes and the lists hold n items each at most, so the space is O(n).

Two plain loops also keep a long chain safe. A version that calls itself for each child would go 100,000 calls deep on a chain of 100,000 nodes, and could run out of stack.
