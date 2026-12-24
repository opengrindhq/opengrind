You get an array of integers, `nums`, in strictly increasing order. Build a binary search tree that holds each of these values exactly once and is height-balanced. Return its root.

- **Binary search tree:** at every node, all values in its left subtree are smaller, and all values in its right subtree are larger.
- **Height-balanced:** at every node, the heights of the left and right subtrees differ by at most one.

<figure data-figure="question"></figure>

If more than one tree fits, return any of them.

## Constraints

- `1 <= nums.length <= 10000`
- `-10000 <= nums[i] <= 10000`
- `nums` is in strictly increasing order, so no value repeats.
