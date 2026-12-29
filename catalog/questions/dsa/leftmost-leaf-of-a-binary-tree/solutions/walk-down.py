def leftmost_leaf(root):
    node = root
    while True:
        if node.left is not None:
            node = node.left
        elif node.right is not None:
            node = node.right
        else:
            return node.val
