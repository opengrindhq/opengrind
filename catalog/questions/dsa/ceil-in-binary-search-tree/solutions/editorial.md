## Collect every value, then scan

The key may not be in the tree at all. So we can't just look it up: we need the smallest value that is at least the key. Say that such a value fits.

The plain way is to read everything. Copy every value into a list, then go through the list. The first value that fits becomes the candidate, the best answer so far. A smaller value that also fits replaces it.

The picture below scans the first example, where the key is 5.

<figure data-figure="every-value"></figure>

This is correct, because the answer is one of the values and no value is skipped. It reads all N values and keeps them in a list, so it takes O(N) time and O(N) space.

But look at 10, 12 and 14. All three are on the right of 8, so all three are larger than 8. Since 8 already fits, reading them was wasted work.

## Rule out one side at each node

In a search tree, comparing one node with the key settles a whole side of that node. There are only two cases.

- **The node is at least the key.** It fits, so it becomes the candidate. Everything on its right is larger, so only the left can hold a smaller answer. Go left.
- **The node is below the key.** Everything on its left is smaller still, so none of it fits. Go right.

Start at the root and repeat until there is no child to go to. The code keeps the candidate in `best`, which starts at -1. The picture below runs this on the same example. Watch the crosses: most of them fall on nodes that are never read.

<figure data-figure="one-side"></figure>

Three nodes are read instead of seven.

### Why nothing is missed

Every node is either read or crossed out unread. A node crossed out unread is below the key, or it is larger than a node that already fits. Neither kind can be the answer.

A new candidate always replaces the old one, with no comparison between them. That is safe: after a candidate we go left, so every later node is smaller than it.

If the key itself is in the tree, its node becomes the candidate. Everything on its left is below the key, so the candidate never changes again.

### When nothing fits

In the second example the key is 15, larger than every value. No node becomes the candidate, so `best` is still -1 at the end.

<figure data-figure="nothing-fits"></figure>

Values can be 0, so starting `best` at 0 would look like a real answer. The second example catches that.

### Two near-misses

The node where the path ends need not be the answer. The picture below shows a version that remembers only its last node, on the test `ancestor-answer`.

<figure data-figure="last-node"></figure>

The other slip is going right after finding a candidate. Values there are larger, so the candidate only gets worse. On `left-subtree-answer` the key is 36 and the answer is 40, but this slip returns 80.

### Cost

The code reads one node per level and never goes back up. That is O(H) time, where H is the height of the tree. A balanced tree has a height of about log N. A tree that is one long chain can have height N, so there the worst case is no better than the scan.

It keeps one node and one number, so the space is O(1) for any shape.
