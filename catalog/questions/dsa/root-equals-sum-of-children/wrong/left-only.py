def check_tree(root: TreeNode) -> bool:
    # Wrong on purpose: compares the top node with the left child only.
    return root.val == root.left.val
