def flatten(root: TreeNode) -> None:
    # Wrong on purpose: the left part is moved into the right slot, but the old right subtree is never attached to its end.
    def go(node):
        if node is None:
            return
        go(node.left)
        go(node.right)
        left = node.left
        node.left = None
        node.right = left

    go(root)
