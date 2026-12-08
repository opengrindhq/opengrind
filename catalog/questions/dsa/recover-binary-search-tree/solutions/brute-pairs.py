def recover_tree(root: TreeNode) -> None:
    nodes = []
    stack = [root]
    while stack:
        node = stack.pop()
        if node is None:
            continue
        nodes.append(node)
        stack.append(node.left)
        stack.append(node.right)

    def is_search_tree(top):
        values = []
        pending = []
        node = top
        while pending or node is not None:
            while node is not None:
                pending.append(node)
                node = node.left
            node = pending.pop()
            values.append(node.val)
            node = node.right
        return all(values[k] < values[k + 1] for k in range(len(values) - 1))

    for i in range(len(nodes)):
        for j in range(i + 1, len(nodes)):
            a, b = nodes[i], nodes[j]
            a.val, b.val = b.val, a.val
            if is_search_tree(root):
                return
            a.val, b.val = b.val, a.val
