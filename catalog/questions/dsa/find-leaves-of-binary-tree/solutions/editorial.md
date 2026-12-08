## Peel the leaves off, one walk per round

Repeat this until the tree is empty: walk the whole tree, collect every leaf from left to right, and cut those leaves off. Each round is right on its own, and the rounds come out in the correct order.

The cost is that every round walks the whole tree again. For at most 100 nodes this is fast enough, so it is a fine answer to give first. The walk to collect leaves must cut a parent only after its children have been cut, or the parent would leave a round early.

## File every node into its round, in one walk

A node leaves in the round that equals its height: the most steps down from it to a leaf. A leaf has height 0. A node's height is one more than the largest height among its children, so a node always leaves after its tallest child.

Walk the tree once, handling the left child, then the right child, then the node. Put the node into the group for its height. Groups are created as they are needed, and the leaves of each group come out from left to right because the left side is always handled first.

Take the tree `[7, 3, 9, 1, 5]`. The leaves 1, 5 and 9 have height 0, so the first round is `[1, 5, 9]`. Node 3 has height 1 because its children are leaves. Node 7 has height 2 because the tallest path below it is 7, 3, 1. The rounds are `[1, 5, 9]`, `[3]` and `[7]`.

The walk visits each node once, so the time is O(n) for `n` nodes. The output holds every node once, and the walk uses extra space for the height of the tree.
