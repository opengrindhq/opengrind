def binary_tree_to_bst(root):
    nodes = []
    stack = []
    node = root
    while stack or node:
        while node:
            stack.append(node)
            node = node.left
        node = stack.pop()
        nodes.append(node)
        node = node.right
    values = sorted(n.val for n in nodes)
    for n, v in zip(nodes, values):
        n.val = v
    return root
