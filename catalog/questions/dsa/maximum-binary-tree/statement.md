You are given `nums`, a list of different integers. Build a binary tree from it and return its root.

<figure data-figure="question"></figure>

The tree follows three rules:

- The largest value in the list is the root.
- The values before it form the root's left subtree, built by the same rules.
- The values after it form the root's right subtree, built by the same rules.

If one side has no values, the root has no child on that side.

## Constraints

- `1 <= nums.length <= 1000`
- `0 <= nums[i] <= 1000`
- No value repeats.
