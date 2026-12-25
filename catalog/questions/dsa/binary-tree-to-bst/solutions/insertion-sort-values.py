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
        count = len(nodes)
        node = node.right
    values = []
    for n in nodes:
        taken = n.val
        values.append(taken)
        i = len(values) - 1
        while i > 0 and values[i - 1] > taken:
            values[i] = values[i - 1]
            i -= 1
        values[i] = taken
    for k in range(count):
        nodes[k].val = values[k]
    return root
