def distance_k(root, target, k):
    # Wrong on purpose: keeps every layer it reaches, not only the last one.
    parent = {root: None}
    stack = [root]
    while stack:
        node = stack.pop()
        for child in (node.left, node.right):
            if child is not None:
                parent[child] = node
                stack.append(child)

    seen = {target}
    layer = [target]
    found = [target]
    for _ in range(k):
        nxt = []
        for node in layer:
            for near in (node.left, node.right, parent[node]):
                if near is not None and near not in seen:
                    seen.add(near)
                    nxt.append(near)
        layer = nxt
        found.extend(nxt)
    return [node.val for node in found]
