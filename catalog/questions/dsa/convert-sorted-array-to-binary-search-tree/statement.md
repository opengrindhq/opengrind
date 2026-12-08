You get an array of integers, `nums`, sorted in strictly increasing order. Build a binary search tree that holds exactly these values, each one once, and that stays balanced in height.

In a binary search tree, the values in a node's left side are smaller than the node, and the values on its right side are larger. A tree is height-balanced when, at every node, the heights of its left side and right side differ by at most one.

Return the root of any tree that meets both rules. More than one tree can fit, and any of them is accepted.

The checker reads the tree you return and accepts it only if it is a binary search tree that holds exactly these values, and it is height-balanced at every node. It does not care which valid tree you build.

## Constraints

- `1 <= nums.length <= 10000`
- `-10000 <= nums[i] <= 10000`
- `nums` is sorted in strictly increasing order.
