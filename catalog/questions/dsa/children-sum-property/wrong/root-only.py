def check_children_sum(root):
    # Wrong on purpose: only the root is checked.
    if root.left is None and root.right is None:
        return True
    total = 0
    if root.left is not None:
        total += root.left.val
    if root.right is not None:
        total += root.right.val
    return root.val == total
