def find_closest_leaf(root, k):
    # Build the neighbour lists once: each node's children and its parent.
    near = {}
    nodes = []
    target = None
    stack = [root]
    while stack:
        node = stack.pop()
        nodes.append(node)
        if node.val == k:
            target = node
        near.setdefault(id(node), [])
        for child in (node.left, node.right):
            if child is not None:
                near[id(node)].append(child)
                near.setdefault(id(child), []).append(node)
                stack.append(child)
    best = None
    for leaf in nodes:
        if leaf.left is not None or leaf.right is not None:
            continue
        # Walk outward from this leaf and note how far the target is.
        dist = {id(leaf): 0}
        queue = [leaf]
        for node in queue:
            if node is target:
                break
            for nb in near[id(node)]:
                if id(nb) not in dist:
                    dist[id(nb)] = dist[id(node)] + 1
                    queue.append(nb)
        d = dist[id(target)]
        if best is None or (d, leaf.val) < best:
            best = (d, leaf.val)
    return best[1]
