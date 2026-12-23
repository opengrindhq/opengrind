You are given the `root` of a binary search tree and an integer `target`. Each node holds one integer. Every value in a node's left subtree is smaller than that node's value, and every value in its right subtree is larger, so no value repeats.

Return the value in the tree that is closest to `target`. The distance between two numbers is their absolute difference. If two values are equally close, return the smaller one.

The target may or may not be in the tree. The picture shows the tree of the fourth example, where the target is 17.

<figure data-figure="question"></figure>

## Constraints

- The number of nodes in the tree is between 1 and 10^4.
- `0 <= Node.val <= 10^9`
- `-10^9 <= target <= 10^9`
