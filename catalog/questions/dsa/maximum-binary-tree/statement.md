You are given a list `nums` of whole numbers. Every value in the list is different.

Build a binary tree from it using these rules:

- The largest value becomes the root.
- The values to the left of the largest form the left subtree, built by the same rules.
- The values to the right of the largest form the right subtree, built by the same rules.

Return the root of the tree built from `nums`.

## Constraints

- `1 <= nums.length <= 1000`
- `0 <= nums[i] <= 1000`
- All values in `nums` are distinct.
