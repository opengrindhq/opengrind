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
    values = []
    for n in nodes:
        v = n.val
        values.append(v)
        i = len(values) - 1
        while i > 0 and values[i - 1] > v:
            values[i] = values[i - 1]
            i -= 1
        values[i] = v
    for n, v in zip(nodes, values):
        n.val = v
    return root
