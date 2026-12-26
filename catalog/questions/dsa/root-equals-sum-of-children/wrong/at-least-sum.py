def check_tree(root: TreeNode) -> bool:
    # Wrong on purpose: asks whether the top node is at least the total of its children.
    return root.val >= root.left.val + root.right.val
