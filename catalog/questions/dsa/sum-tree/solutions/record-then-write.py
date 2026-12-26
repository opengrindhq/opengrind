def sum_tree(root):
    nodes = []
    todo = [root] if root is not None else []
    while todo:
        node = todo.pop()
        nodes.append(node)
        if node.left is not None:
            todo.append(node.left)
        if node.right is not None:
            todo.append(node.right)
    # Read only: every child still holds its original value.
    totals = []
    for node in nodes:
        left = node.left.val if node.left is not None else 0
        right = node.right.val if node.right is not None else 0
        total = left + right
        totals.append(total)
    # Every total is noted, so the original values can go.
    for node, new_value in zip(nodes, totals):
        node.val = new_value
    result = []
    todo = [root] if root is not None else []
    while todo:
        node = todo.pop()
        result.append(node.val)
        if node.right is not None:
            todo.append(node.right)
        if node.left is not None:
            todo.append(node.left)
    return result
