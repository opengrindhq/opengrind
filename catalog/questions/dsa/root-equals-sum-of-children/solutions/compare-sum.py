def check_tree(root: TreeNode) -> bool:
    return root.val == root.left.val + root.right.val
