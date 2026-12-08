def prune_tree(root):
    # A subtree is kept only if a 1 appears somewhere inside it. Each node searches its own subtree.
    def has_one(node):
        return node is not None and (node.val == 1 or has_one(node.left) or has_one(node.right))

    if root is None or not has_one(root):
        return None
    root.left = prune_tree(root.left)
    root.right = prune_tree(root.right)
    return root
