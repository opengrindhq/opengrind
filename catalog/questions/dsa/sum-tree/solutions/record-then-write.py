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
    totals = []
    for node in nodes:
        total = 0
        if node.left is not None:
            total += node.left.val
        if node.right is not None:
            total += node.right.val
        totals.append(total)
    for node, total in zip(nodes, totals):
        node.val = total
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
