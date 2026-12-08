def sum_leaf_nodes(root):
    # Wrong on purpose: adds every node's value, forgetting the leaf check.
    if root is None:
        return 0
    total = 0
    stack = [root]
    while stack:
        node = stack.pop()
        total += node.val
        stack.extend(node.children)
    return total
