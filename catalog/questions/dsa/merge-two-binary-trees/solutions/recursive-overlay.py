def merge_trees(root1, root2):
    # An empty side ends the work here: the other tree's part is already the answer.
    if root1 is None:
        return root2
    if root2 is None:
        return root1
    merged = TreeNode(root1.val + root2.val)
    merged.left = merge_trees(root1.left, root2.left)
    merged.right = merge_trees(root1.right, root2.right)
    return merged
