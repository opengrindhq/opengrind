def sum_of_left_leaves(root: TreeNode) -> int:
    # Wrong on purpose: adds up every leaf, whichever side it hangs on.
    if root is None:
        return 0
    if root.left is None and root.right is None:
        return root.val
    return sum_of_left_leaves(root.left) + sum_of_left_leaves(root.right)
