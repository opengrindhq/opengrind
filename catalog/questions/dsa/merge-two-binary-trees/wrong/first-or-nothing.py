def merge_trees(root1, root2):
    # Wrong on purpose: when either side is empty it returns the first tree's side, even when that is the empty one.
    if root1 is None or root2 is None:
        return root1
    merged = TreeNode(root1.val + root2.val)
    merged.left = merge_trees(root1.left, root2.left)
    merged.right = merge_trees(root1.right, root2.right)
    return merged
