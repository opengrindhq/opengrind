def count_nodes(root):
    if root is None:
        return 0
    height = 0
    node = root
    while node is not None:
        height += 1
        node = node.left
    return (1 << height) - 1
