def clone_tree(root):
    # Wrong on purpose: a shallow copy. The copy's children are the original nodes.
    if root is None:
        return None
    return Node(root.val, list(root.children))
