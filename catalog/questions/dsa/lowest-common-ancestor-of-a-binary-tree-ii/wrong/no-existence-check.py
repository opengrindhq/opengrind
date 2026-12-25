def lowest_common_ancestor(root, p, q):
    # Wrong on purpose: the usual one-pass search, which returns whichever value it finds even when the other is missing.
    def search(node):
        if node is None:
            return None
        value = node.val
        if value == p or value == q:
            return value
        left = search(node.left)
        right = search(node.right)
        if left is not None and right is not None:
            return value
        return left if left is not None else right

    found = search(root)
    return [] if found is None else [found]
