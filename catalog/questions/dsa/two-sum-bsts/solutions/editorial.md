## Search the second tree for each partner

The two values can be anywhere in their trees. Trying every pair means up to 25 million sums, with 5000 nodes in each tree.

But once you pick a value from the first tree, you know what the other must be: `target` minus that value. Call it the partner. The only question left is whether the second tree holds it.

The second tree is a search tree, so look for the partner from its root. Go left when the partner is smaller than the node, and right when it is larger. That is the only path where the partner could be. If the path runs out, the partner isn't in the tree.

The picture below runs this on the fourth example. Watch the grid: each search settles a whole row of pairs. Watch the blue nodes too, because every search starts again from the root.

<figure data-figure="search-each"></figure>

Notice the first two values, 8 and 12. They add up to 20, but both are in the first tree. The search never looks there, so it can't be fooled.

Say the first tree has `n` nodes and the second has `m`. A search makes at most `h` comparisons, where `h` is the second tree's height. All the searches together take O(n × h) time. The only memory is the first tree's nodes still to visit, which is O(height of the first tree).

In a balanced tree of 5000 nodes, `h` is only 13. In one long chain, `h` is `m`, so the worst case is O(n × m).

## Remember the first tree's values

The searches keep asking one kind of question: does the other tree hold this value? A hash set answers that in constant time on average, whatever shape the tree has.

So walk the first tree once and put its values in a set. Then walk the second tree. For each value, ask the set for its partner. If the partner is there, return true. If the walk ends without one, return false.

The picture below starts once the set is full. Each question now settles a whole column of pairs. The searches needed ten comparisons on these trees. The set needs three questions.

<figure data-figure="ask-the-set"></figure>

### Why no pair is missed

Each value has only one possible partner. If the set doesn't hold it, no pair uses that value, and its whole column is out. The picture below shows the second example, where every column goes.

<figure data-figure="no-pair"></figure>

### Keep the trees apart

Only the first tree's values go into the set, and only the second tree's values ask. Suppose you put both trees' values in one set. Then two values from the same tree can pair up. The `same-tree-trap` test catches this: 5 and 1 make the target 6, but both are in the first tree.

The opposite mistake is to skip a partner that equals the value itself. In `half-target-trap` each tree holds one 4, and the target is 8. The two 4s come from different trees, so the answer is true.

### Cost

Every node is visited at most once, with one addition to the set or one question. That is O(n + m) time on average. The set takes O(n) space. The second tree's nodes still to visit take O(h), so the total is O(n + h).

This walk never uses the order inside the trees, so it works on any two binary trees.
