def distance_k(root, target, k):
    # Wrong on purpose: no seen set, so each step can go straight back the way it came.
    parent = {root: None}
    stack = [root]
    while stack:
        node = stack.pop()
        for child in (node.left, node.right):
            if child is not None:
                parent[child] = node
                stack.append(child)

    layer = [target]
    for _ in range(k):
        layer = [near for node in layer for near in (node.left, node.right, parent[node]) if near is not None]
    return [node.val for node in layer]
