def binary_tree_to_bst(root):
    # Wrong on purpose: values are written back level by level, not in reading order.
    nodes = []
    queue = [root]
    i = 0
    while i < len(queue):
        node = queue[i]
        i += 1
        nodes.append(node)
        if node.left:
            queue.append(node.left)
        if node.right:
            queue.append(node.right)
    values = sorted(n.val for n in nodes)
    for n, v in zip(nodes, values):
        n.val = v
    return root
