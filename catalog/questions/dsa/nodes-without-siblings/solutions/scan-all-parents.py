def nodes_without_siblings(root) -> list[int]:
    if root is None:
        return []
    nodes = []
    stack = [root]
    while stack:
        node = stack.pop()
        nodes.append(node)
        if node.left is not None:
            stack.append(node.left)
        if node.right is not None:
            stack.append(node.right)
    result = []
    looks = 0  # how many nodes all the searches looked at
    for node in nodes:
        if node is root:
            continue
        for parent in nodes:
            looks += 1
            if parent.left is node or parent.right is node:
                if parent.left is None or parent.right is None:
                    result.append(node.val)
                break
    return result
