def prune_tree(root):
    # Prune the children first. A 0 node with no children left has nothing worth keeping.
    if root is None:
        return None
    root.left = prune_tree(root.left)
    root.right = prune_tree(root.right)
    if root.val == 0 and root.left is None and root.right is None:
        return None
    return root
