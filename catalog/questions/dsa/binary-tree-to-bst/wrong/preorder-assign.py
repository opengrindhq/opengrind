def binary_tree_to_bst(root):
    # Wrong on purpose: values are written back in preorder, each node before its left side, not in reading order.
    nodes = []
    stack = [root]
    while stack:
        node = stack.pop()
        nodes.append(node)
        if node.right:
            stack.append(node.right)
        if node.left:
            stack.append(node.left)
    values = sorted(n.val for n in nodes)
    for n, v in zip(nodes, values):
        n.val = v
    return root
