def leftmost_leaf(root):
    # Wrong on purpose: walk down left children only, and stop at the first node with no left child.
    node = root
    while node.left is not None:
        node = node.left
    return node.val
