def split_bst(root, target):
    # Returns the roots of the small part and the big part of the subtree at node.
    def split(node):
        if node is None:
            return None, None
        if node.val <= target:
            small, big = split(node.right)
            node.right = small
            return node, big
        small, big = split(node.left)
        node.left = big
        return small, node

    small, big = split(root)
    return [small, big]
