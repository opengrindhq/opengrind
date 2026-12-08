def trim_bst(root: TreeNode, low: int, high: int) -> TreeNode:
    # Wrong on purpose: only the root is checked, and the rest of the tree is kept as it is.
    if root is None:
        return None
    if root.val < low:
        return root.right
    if root.val > high:
        return root.left
    return root
