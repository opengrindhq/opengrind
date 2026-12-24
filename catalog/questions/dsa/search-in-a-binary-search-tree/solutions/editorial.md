## Check every node

The node we want could be anywhere in the tree. Nothing marks it from the outside.

The plain way is to check every node. Keep a list of nodes still to check, starting with the root. Take one off the list and compare it. If it doesn't hold `val`, add its children to the list. Stop at the first match, or when the list is empty.

The picture below looks for 11 in the first example. Watch where the search goes after the root.

<figure data-figure="every-node"></figure>

It gives the right answer on any binary tree, ordered or not. But it checked 30, 40 and 25, and all of them are on the right of 20. Every value there is larger than 20, so 11 could never be among them. The order of the tree could have told it which side to take, and it never asked.

In the worst case it checks all `n` nodes, so it takes O(n) time. The list holds at most about one waiting node for each level. That is O(h) space, where h is the height of the tree.

## Step left or right by comparison

In a binary search tree, one comparison tells you which side to search. If `val` is smaller than the node's value, it can't be on the right, because everything there is larger. If `val` is larger, it can't be on the left. So a whole side is ruled out, however many nodes it has.

Start at the root and compare. If the values are equal, this is the node. Otherwise go to the child on the side that is left, and compare again.

The picture below runs this on the same tree. Watch the crosses: they mark nodes that are never compared.

<figure data-figure="one-side"></figure>

The match is returned as it sits in the tree. Its children are still attached, so the whole subtree comes back with it. There is nothing to copy or build.

### When the value isn't there

The walk can also reach a child that doesn't exist. The picture below looks for 26 in the third example. The blank circles are the empty places under the bottom nodes.

<figure data-figure="not-there"></figure>

Every other place was ruled out by some comparison. The only place left is empty, so 26 is not in the tree and the answer is `null`.

A common slip is to return the last node compared instead. The `trap-last-visited` test looks for 13, and that slip returns the node 12.

### Why nothing is missed

A side is crossed out only when every value on it is too large or too small. So the node we want is never crossed out. If it exists, it is always at the current node or below it. Each step goes one level down, so the walk must end.

### Cost

The walk compares at most one node on each level, with constant work at each. That is O(h) time.

What h is depends on the shape of the tree. A balanced tree has a height of about log n, so each comparison removes about half of the nodes left. This is binary search, done on a tree. A tree that is one long chain has height n, and the walk may compare every node. There, a comparison rules out only an empty side.

Only the current node is stored, so the space is O(1).
