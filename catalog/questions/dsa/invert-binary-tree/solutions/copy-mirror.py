def invert_tree(root):
    if root is None:
        return None
    # The copy's left side is the mirrored right side, and its right side the mirrored left side.
    left = invert_tree(root.right)
    right = invert_tree(root.left)
    return TreeNode(root.val, left, right)
