## Walk down to the key, keeping the nearest neighbours seen

The two neighbours can be far from the key in the tree. One may sit deep below it, and the other high above it.

The plain way is to list every value in sorted order. In a search tree, smaller values are on a node's left and larger ones on its right. So write down a node's left side, then the node, then its right side, and do the same inside each side. This is an in-order traversal. The neighbours sit beside the key in that list. But we visit all `n` nodes to find two values, and the list takes O(n) space.

### Keep one candidate on each side

Walk from the root to the key instead. Each node on the way is on one side of the key.

- **The node is bigger than the key.** It is a candidate for the successor. Everything on its right is bigger still, so further from the key. Go left.
- **The node is smaller than the key.** It is a candidate for the predecessor. Everything on its left is smaller still. Go right.

The picture below looks for the key 5. Watch the row: the values still open close in on the key from both sides.

<figure data-figure="two-candidates"></figure>

A new candidate always beats the old one on its side, so the code replaces it without comparing. After going left at 10, every later node is smaller than 10. The same holds in mirror image for the predecessor.

### Then look below the key

When the walk stops, only the nodes below the key are left. The picture below uses the same tree, with 4 as the key.

<figure data-figure="below-key"></figure>

A value below the key always beats the candidate on its side. The biggest value on the key's left side is the predecessor. The smallest on its right side is the successor. If a side is empty, the candidate stands.

A side with no value and no candidate stays `-1`. With the largest key, for example, the walk never passes a bigger node, and nothing is on its right. A tree of one node returns `[-1, -1]`.

### Why nothing is missed

Each turn crosses out only values that lie beyond a candidate. The last look finds the biggest value on the key's left side and the smallest on its right. Each one beats the candidate and everything else on its side. So every value but the two answers is ruled out.

Three near-misses fail:

- Looking only below the key finds nothing when the key is a leaf. Take a root 20 with children 8 and 30, and 4 and 12 under the 8. For the key 4 it misses the 8 above.
- Taking the key's own child is too early. If the key 50 has the left child 30, and 40 is on the right of 30, then 40 is nearer.
- Falling back on the key's parent alone misses a candidate higher up, as the picture below shows.

<figure data-figure="only-the-parent"></figure>

### Cost

The walk to the key looks at one node per level. Each look below the key also only goes down. So the time is O(h), where `h` is the height of the tree. That is about log n levels in a balanced tree. In a single long chain it is `n`, no better than the list. We store a few variables, so the space is O(1).
