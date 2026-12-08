def merge_trees(root1, root2):
    # Wrong on purpose: the left sides are merged, but on the right only one side is kept.
    if root1 is None:
        return root2
    if root2 is None:
        return root1
    right = root1.right if root1.right is not None else root2.right
    return TreeNode(root1.val + root2.val, merge_trees(root1.left, root2.left), right)
