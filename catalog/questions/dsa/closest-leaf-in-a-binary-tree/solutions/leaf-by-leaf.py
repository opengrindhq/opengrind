def find_closest_leaf(root, k):
    # Build the neighbour lists once: each node's children and its parent.
    near = {}
    nodes = []
    target = None
    stack = [root]
    while stack:
        current = stack.pop()
        nodes.append(current)
        if current.val == k:
            target = current
        near.setdefault(id(current), [])
        for child in (current.left, current.right):
            if child is not None:
                near[id(current)].append(child)
                near.setdefault(id(child), []).append(current)
                stack.append(child)
    best = None
    for leaf in nodes:
        if leaf.left is not None or leaf.right is not None:
            continue
        # Walk from this leaf and count the edges to the target.
        dist = {id(leaf): 0}
        queue = [leaf]
        for node in queue:
            edges = dist[id(node)]  # from this leaf to node
            if node is target:
                break
            for nb in near[id(node)]:
                if id(nb) not in dist:
                    dist[id(nb)] = edges + 1
                    queue.append(nb)
        d = dist[id(target)]
        if best is None or (d, leaf.val) < best:
            best = (d, leaf.val)
    return best[1]
