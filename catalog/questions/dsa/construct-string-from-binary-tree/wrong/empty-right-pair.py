def tree_to_string(root: TreeNode) -> str:
    # Wrong on purpose: adds an empty right pair after a left child that has no right sibling.
    if root is None:
        return ""
    s = str(root.val)
    if root.left is None and root.right is None:
        return s
    s += "(" + tree_to_string(root.left) + ")"
    if root.right is not None:
        s += "(" + tree_to_string(root.right) + ")"
    elif root.left is not None:
        s += "()"
    return s
