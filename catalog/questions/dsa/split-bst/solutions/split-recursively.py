def split_bst(root, target):
    # Splits the subtree at node. Returns the top of its small part and of its big part.
    def split(node):
        if node is None:
            return None, None
        if node.val <= target:
            small, big = split(node.right)
            node.right = small
            parts = (node, big)
        else:
            small, big = split(node.left)
            node.left = big
            parts = (small, node)
        return parts

    small, big = split(root)
    return [small, big]
