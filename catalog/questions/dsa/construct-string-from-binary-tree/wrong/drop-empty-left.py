def tree_to_string(root: TreeNode) -> str:
    # Wrong on purpose: leaves out the empty pair even when only a right child is present.
    if root is None:
        return ""
    left = tree_to_string(root.left)
    right = tree_to_string(root.right)
    out = str(root.val)
    if left:
        out += f"({left})"
    if right:
        out += f"({right})"
    return out
