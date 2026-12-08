def sum_leaf_nodes(root):
    if root is None:
        return 0
    total = 0
    stack = [root]
    while stack:
        node = stack.pop()
        if not node.children:
            total += node.val
        else:
            stack.extend(node.children)
    return total
