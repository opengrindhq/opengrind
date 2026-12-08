def is_unival_tree(root: TreeNode) -> bool:
    # Wrong on purpose: follows only the left children.
    target = root.val
    node = root
    while node is not None:
        if node.val != target:
            return False
        node = node.left
    return True
