def is_unival_tree(root: TreeNode) -> bool:
    # Wrong on purpose: compares only the root's two children with the root.
    target = root.val
    for child in (root.left, root.right):
        if child is not None and child.val != target:
            return False
    return True
