def has_path_sum(root, target_sum: int) -> bool:
    if root is None:
        return False
    # One walk notes each node's parent and collects the leaves.
    parent = {root: None}
    leaves = []
    stack = [root]
    while stack:
        node = stack.pop()
        if node.left is None and node.right is None:
            leaves.append(node)
        for child in (node.left, node.right):
            if child is not None:
                parent[child] = node
                stack.append(child)
    for leaf in leaves:
        total = 0
        current = leaf
        while current is not None:
            value = current.val
            total += value
            current = parent[current]
        if total == target_sum:
            return True
    return False
