## Collect the values in order, then take the next one

The next value up can be far from `p`. It may sit deep below `p`, or high above it. Nothing in the node says which.

The plain way is to put all the values in order first. In a search tree, everything on a node's left is smaller and everything on its right is larger. So write down a node's left side, then the node, then its right side, and do the same inside each side. The values come out from smallest to largest. This is called an in-order traversal.

Then find `p` in the list and return the node after it. If `p` is last, nothing is bigger, so return null.

The picture below walks the last example. Watch what happens right after 20, which is `p`.

<figure data-figure="list-in-order"></figure>

It is correct, because the list holds every value in order. But it visits all `n` nodes to find a single one. That is O(n) time, and the list takes O(n) space.

## Search from the root, keeping the last bigger node

Comparing one node with `p` already rules out part of the tree.

- **The node is bigger than `p`.** It could be the answer, so keep it as the candidate. Its right side holds only bigger values, so none there can beat it. Go left, to look for something smaller that is still bigger than `p`.
- **The node is not bigger than `p`.** It can't be the answer, and neither can anything on its left. Go right.

When the walk runs out of nodes, the candidate is the answer.

The picture below runs this on the same tree. Watch the crosses: the walk looks at four nodes, and each look rules out more of the tree.

<figure data-figure="keep-candidate"></figure>

The candidate only gets better. After keeping 50 the walk goes left, so every later node is smaller than 50. A new candidate always beats the old one, with no comparison needed.

### When p has no right side

In that tree the answer was below `p`. If `p` has no right side, any answer must be above it. The code doesn't need a second case. In the first example `p` is 12, and the picture below shows the walk keeping 15 on its way down.

<figure data-figure="turned-left-above"></figure>

If the walk never meets a bigger node, no candidate is ever kept. Then `p` is the largest value, and the walk returns null, as it should.

### Why nothing is missed

Each step drops only nodes that can't be the answer. They are either not bigger than `p`, or bigger than the candidate already kept. The walk stops when nothing is left to look at, so the candidate is the smallest bigger value.

Two near-misses break this, and the test `right-subtree-min` catches both. There `p` is the root 10, its right child is 15, and 12 sits to the left of 15.

- Stopping when the walk reaches `p` never looks on its right. It returns null.
- Returning `p`'s right child gives 15. But 12 is smaller and still bigger than 10.

### Cost

The walk looks at one node per level and never comes back up. That is O(h) time, where `h` is the height of the tree. It is about log n when the tree is balanced, and `n` when the tree is one long chain. Only the current node and the candidate are stored, so it is O(1) space.
