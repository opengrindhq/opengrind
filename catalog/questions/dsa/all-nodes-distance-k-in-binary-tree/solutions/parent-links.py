def distance_k(root, target, k):
    parent = {root: None}
    stack = [root]
    while stack:
        current = stack.pop()
        for child in (current.left, current.right):
            if child is not None:
                parent[child] = current
                stack.append(child)

    seen = {target}
    layer = [target]
    for steps in range(1, k + 1):
        nxt = []
        for node in layer:
            above = parent[node]
            for near in (node.left, node.right, above):
                if near is not None and near not in seen:
                    seen.add(near)
                    nxt.append(near)
        layer = nxt
    return [node.val for node in layer]
