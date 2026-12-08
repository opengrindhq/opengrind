def sum_of_left_leaves(root: TreeNode) -> int:
    # Wrong on purpose: adds every left child, without checking that it is a leaf.
    if root is None:
        return 0
    total = root.left.val if root.left is not None else 0
    return total + sum_of_left_leaves(root.left) + sum_of_left_leaves(root.right)
