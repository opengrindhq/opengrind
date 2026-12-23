def recover_tree(root: TreeNode) -> None:
    nodes = []
    values = []
    pending = []
    node = root
    while pending or node is not None:
        while node is not None:
            pending.append(node)
            node = node.left
        node = pending.pop()
        nodes.append(node)
        values.append(node.val)
        node = node.right

    first = None
    second = None
    for k in range(len(nodes) - 1):
        earlier = values[k]
        later = values[k + 1]
        if earlier > later:
            if first is None:
                first = nodes[k]
            second = nodes[k + 1]
    first.val, second.val = second.val, first.val
