## Walk each node's subtree

For each node, walk down through its subtree and add up the values. Record that total, then move on to the next node. Once every node has a total, count how often each total appears and return the ones with the highest count. This is correct, and it is easy to write, but a node near the top is walked again by every node below it. On a chain of 10,000 nodes that is about fifty million steps, so the time is O(n²). On a balanced tree it is O(n log n).

## Work up from the leaves

A node's subtree is the node itself plus its left and right subtrees. So its total is its own value plus the totals of its two children, and those children's totals are ready once the children are handled. The trick is to visit every child before its parent.

A simple way is to walk the tree once, parents first, into a list. Then go through that list in reverse: every node comes after its descendants, so the children's totals are always ready. For each node, add its value to its children's totals, store the result, and count it in a dictionary. At the end, find the highest count and return every total that has it.

Here is the walk on the second example, `[1, 2, -1]`, a root 1 with leaves 2 and -1:

| Node | Value | Children's totals | Total | Count of this total |
|---|---|---|---|---|
| leaf 2 | 2 | none | 2 | 1 |
| leaf -1 | -1 | none | -1 | 1 |
| root | 1 | 2 and -1 | 2 | 2 |

The total 2 appears twice, and -1 once, so the answer is [2].

Each node is handled once, so the time is O(n) and the space is O(n). The walk is written with a stack rather than recursion, so a chain of 10,000 nodes does not overflow the call stack.
