def recover_tree(root: TreeNode) -> None:
    # Wrong on purpose: swaps only the two neighbours at the first break in order.
    nodes = []
    pending = []
    node = root
    while pending or node is not None:
        while node is not None:
            pending.append(node)
            node = node.left
        node = pending.pop()
        nodes.append(node)
        node = node.right

    for k in range(len(nodes) - 1):
        if nodes[k].val > nodes[k + 1].val:
            nodes[k].val, nodes[k + 1].val = nodes[k + 1].val, nodes[k].val
            return
