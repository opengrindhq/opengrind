def merge_trees(root1, root2):
    if root1 is None:
        return root2
    if root2 is None:
        return root1
    return TreeNode(root1.val + root2.val,
                    merge_trees(root1.left, root2.left),
                    merge_trees(root1.right, root2.right))
