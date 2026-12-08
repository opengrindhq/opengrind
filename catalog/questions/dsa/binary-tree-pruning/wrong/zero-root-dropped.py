def prune_tree(root):
    # Wrong on purpose: a node holding 0 is dropped with its whole subtree, even if a 1 sits below it.
    if root is None or root.val == 0:
        return None
    root.left = prune_tree(root.left)
    root.right = prune_tree(root.right)
    return root
