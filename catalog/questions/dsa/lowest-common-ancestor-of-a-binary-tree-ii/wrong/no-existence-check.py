def lowest_common_ancestor(root, p, q):
    # Wrong on purpose: the usual one-pass search, which returns whichever value it finds even when the other is missing.
    def search(node):
        if node is None:
            return None
        if node.val == p or node.val == q:
            return node.val
        left = search(node.left)
        right = search(node.right)
        if left is not None and right is not None:
            return node.val
        return left if left is not None else right

    found = search(root)
    return [] if found is None else [found]
